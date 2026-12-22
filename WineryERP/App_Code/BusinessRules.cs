using System;
using System.Collections.Generic;
using System.Globalization;

/// <summary>
/// Domain rules applied on top of the generic field validation:
/// tank capacity, available wine for transfers / bottling, bottle stock for dispatch,
/// store balance for issues, excise label balance, time / km ordering.
/// </summary>
public static class BusinessRules
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    static object V(Dictionary<string, object> v, string name)
    {
        object o;
        return v.TryGetValue(name, out o) && o != DBNull.Value ? o : null;
    }

    static decimal D(Dictionary<string, object> v, string name)
    {
        object o = V(v, name);
        return o == null ? 0m : Convert.ToDecimal(o, Inv);
    }

    static int I(Dictionary<string, object> v, string name)
    {
        object o = V(v, name);
        return o == null ? 0 : Convert.ToInt32(o, Inv);
    }

    static string L(decimal d) { return d.ToString("#,##0.##", Inv) + " L"; }
    static string N(decimal d) { return d.ToString("#,##0.##", Inv); }
    static string Day(DateTime d) { return d.ToString("d MMM yyyy", Inv); }
    static string S(Dictionary<string, object> v, string name) { object o = V(v, name); return o == null ? null : Convert.ToString(o, Inv); }
    static void Clear(Dictionary<string, object> v, params string[] names) { foreach (var n in names) if (v.ContainsKey(n)) v[n] = DBNull.Value; }
    static int? NInt(object o) { return o == null || o is DBNull ? (int?)null : Convert.ToInt32(o, Inv); }

    static void Order(Dictionary<string, object> v, string first, string second, bool allowEqual, string message, List<string> err)
    {
        var a = V(v, first) as IComparable;
        var b = V(v, second);
        if (a == null || b == null) return;
        int c = a.CompareTo(b);
        if (c > 0 || (!allowEqual && c == 0)) err.Add(message);
    }

    static decimal VesselVolume(int vesselId, int exFill, int exTransfer, int exRun)
    {
        return Db.Dec("SELECT dbo.fn_VesselVolume(@v, @f, @t, @r)",
            Db.P("@v", vesselId), Db.P("@f", exFill), Db.P("@t", exTransfer), Db.P("@r", exRun));
    }

    static decimal Capacity(int vesselId, out string code)
    {
        var dt = Db.Query("SELECT VesselCode, CapacityLitres FROM dbo.Vessels WHERE VesselId = @v", Db.P("@v", vesselId));
        if (dt.Rows.Count == 0) { code = "?"; return 0m; }
        code = Convert.ToString(dt.Rows[0]["VesselCode"]);
        return Convert.ToDecimal(dt.Rows[0]["CapacityLitres"], Inv);
    }

    public static void Validate(EntityDef e, int id, Dictionary<string, object> v, List<string> err)
    {
        // A DG set can run past midnight, so its stop time may be "earlier" than its start time.
        if (e.Name != "DGLogs")
            Order(v, "StartTime", "EndTime", false, "End time must be after start time.", err);
        Order(v, "IssueTime", "ReturnTime", false, "Return time must be after issue time.", err);
        // Attendance: staff come IN, then go OUT. Vehicle logs: the vehicle goes OUT, then comes back IN.
        if (e.Name == "VehicleLogs")
            Order(v, "OutTime", "InTime", false, "In (return) time must be after out time.", err);
        else
            Order(v, "InTime", "OutTime", false, "Out time must be after in time.", err);
        Order(v, "StartKm", "EndKm", true, "End km cannot be less than start km.", err);
        Order(v, "StartDate", "EndDate", true, "End date cannot be before start date.", err);
        Order(v, "ReceivedDate", "ExpiryDate", false, "Expiry date must be after the date received.", err);
        Order(v, "ReceivedDate", "OpenedDate", true, "Opened date cannot be before the date received.", err);
        Order(v, "HourMeterStart", "HourMeterEnd", true, "Hour meter end cannot be less than hour meter start.", err);
        Order(v, "TempMinC", "TempMaxC", true, "Temp Min cannot be above Temp Max.", err);
        Order(v, "RHMinPct", "RHMaxPct", true, "RH Min cannot be above RH Max.", err);
        if (err.Count > 0) return;

        string code;
        switch (e.Name)
        {
            case "TankFillings":
            {
                int vessel = I(v, "VesselId");
                decimal cap = Capacity(vessel, out code);
                decimal cur = VesselVolume(vessel, id, 0, 0);
                decimal vol = D(v, "VolumeLitres");
                if (cur + vol > cap)
                    err.Add("Tank " + code + " can take only " + L(Math.Max(0, cap - cur)) + " more (capacity " + L(cap) + ", holding " + L(cur) + ").");
                break;
            }
            case "Transfers":
            {
                int from = I(v, "FromVesselId"), to = I(v, "ToVesselId");
                decimal vol = D(v, "VolumeLitres"), loss = D(v, "LossLitres");
                string op = Convert.ToString(V(v, "Operation"));
                bool inPlace = op == "Fining" || op == "Filtering";
                if (loss > vol) { err.Add("Loss cannot be more than the volume moved."); break; }
                if (from == to && !inPlace) { err.Add("From and To vessel must be different for " + op + "."); break; }

                decimal curFrom = VesselVolume(from, 0, id, 0);
                Capacity(from, out code);
                if (vol > curFrom) err.Add("Only " + L(curFrom) + " is available in " + code + ".");
                if (from != to)
                {
                    decimal cap = Capacity(to, out code);
                    decimal curTo = VesselVolume(to, 0, id, 0);
                    if (curTo + vol - loss > cap)
                        err.Add(code + " has only " + L(Math.Max(0, cap - curTo)) + " free (capacity " + L(cap) + ").");
                }
                break;
            }
            case "BottlingRuns":
            {
                int vessel = I(v, "VesselId");
                decimal vol = D(v, "VolumeUsedLitres");
                decimal cur = VesselVolume(vessel, 0, 0, id);
                Capacity(vessel, out code);
                if (vol > cur) err.Add("Only " + L(cur) + " of wine is available in " + code + ".");
                decimal bottled = I(v, "BottlesFilled") * D(v, "BottleSizeMl") / 1000m;
                if (bottled > vol * 1.02m)
                    err.Add("Bottles filled x bottle size (" + L(bottled) + ") is more than the wine used (" + L(vol) + ").");
                break;
            }
            case "Dispatches":
            {
                if (id > 0)
                {
                    string status = Convert.ToString(Db.Scalar("SELECT ApprovalStatus FROM dbo.Dispatches WHERE DispatchId = @id", Db.P("@id", id)));
                    if (status != "Pending") { err.Add("Only pending dispatches can be edited (this one is " + status + ")."); break; }
                }
                int run = I(v, "RunId");
                decimal available = Db.Dec(
                    "SELECT r.BottlesFilled - ISNULL((SELECT SUM(BottlesQty) FROM dbo.Dispatches d WHERE d.RunId = r.RunId " +
                    "AND d.ApprovalStatus <> 'Rejected' AND d.DispatchId <> @id), 0) FROM dbo.BottlingRuns r WHERE r.RunId = @run",
                    Db.P("@id", id), Db.P("@run", run));
                if (I(v, "BottlesQty") > available)
                    err.Add("Only " + available.ToString("#,##0", Inv) + " bottles are available from this run (after approved and pending dispatches).");
                break;
            }
            case "StockIssues":
            {
                int item = I(v, "ItemId");
                decimal bal = Db.Dec(
                    "SELECT ISNULL((SELECT SUM(Quantity) FROM dbo.Purchases WHERE ItemId = @i), 0) - " +
                    "ISNULL((SELECT SUM(Quantity) FROM dbo.StockIssues WHERE ItemId = @i AND IssueId <> @id), 0)",
                    Db.P("@i", item), Db.P("@id", id));
                if (D(v, "Quantity") > bal) err.Add("Only " + bal.ToString("#,##0.##", Inv) + " is in stock for this item.");
                break;
            }
            case "ExciseLabelUsage":
            {
                decimal bal = Db.Dec(
                    "SELECT ISNULL((SELECT SUM(QtyReceived) FROM dbo.ExciseLabelReceipts), 0) - " +
                    "ISNULL((SELECT SUM(QtyUsed + ISNULL(QtyDamaged, 0)) FROM dbo.ExciseLabelUsage WHERE UsageId <> @id), 0)",
                    Db.P("@id", id));
                if (I(v, "QtyUsed") + I(v, "QtyDamaged") > bal)
                    err.Add("Only " + bal.ToString("#,##0", Inv) + " excise labels are in hand.");
                break;
            }
            case "Samples":
                ValidateSample(id, v, err);
                break;

            case "LabTests":
            {
                var sm = Db.Query("SELECT SampleCode, SampledAt, BatchId, VesselId FROM dbo.Samples WHERE SampleId = @s", Db.P("@s", I(v, "SampleId")));
                if (sm.Rows.Count == 0) { err.Add("The chosen sample no longer exists."); break; }
                var r = sm.Rows[0];
                string scode = Convert.ToString(r["SampleCode"]);
                int? sBatch = NInt(r["BatchId"]), sVessel = NInt(r["VesselId"]);
                if (V(v, "BatchId") == null && sBatch.HasValue) v["BatchId"] = sBatch.Value;
                else if (V(v, "BatchId") != null && sBatch.HasValue && I(v, "BatchId") != sBatch.Value)
                    err.Add("Sample " + scode + " belongs to a different batch. Leave Batch blank to take it from the sample.");
                if (V(v, "VesselId") == null && sVessel.HasValue) v["VesselId"] = sVessel.Value;
                else if (V(v, "VesselId") != null && sVessel.HasValue && I(v, "VesselId") != sVessel.Value)
                    err.Add("Sample " + scode + " was taken from a different vessel. Leave Vessel blank to take it from the sample.");
                DateTime sampled = Convert.ToDateTime(r["SampledAt"], Inv);
                if (V(v, "TestDate") != null && Convert.ToDateTime(V(v, "TestDate"), Inv).Date < sampled.Date)
                    err.Add("Test date cannot be before the sample was taken (" + Day(sampled) + ").");
                break;
            }

            case "BrixReadings":
            {
                if (V(v, "SampleId") == null) break;
                var sm = Db.Query("SELECT SampleCode, SourceType, SectionId, RowId FROM dbo.Samples WHERE SampleId = @s", Db.P("@s", I(v, "SampleId")));
                if (sm.Rows.Count == 0) { err.Add("The chosen sample no longer exists."); break; }
                var r = sm.Rows[0];
                if (Convert.ToString(r["SourceType"]) != "Vine Row") { err.Add("A Brix reading can only be linked to a Vine Row sample."); break; }
                int? sSec = NInt(r["SectionId"]), sRow = NInt(r["RowId"]);
                if (sSec.HasValue && I(v, "SectionId") != sSec.Value) err.Add("Sample " + r["SampleCode"] + " was taken in a different section.");
                if (V(v, "RowId") == null && sRow.HasValue) v["RowId"] = sRow.Value;
                else if (sRow.HasValue && I(v, "RowId") != sRow.Value) err.Add("Sample " + r["SampleCode"] + " was taken from a different row.");
                break;
            }

            case "ReagentLots":
            {
                if (id > 0)
                {
                    decimal used = Db.Dec("SELECT ISNULL(SUM(Quantity), 0) FROM dbo.ReagentUsage WHERE LotId = @id", Db.P("@id", id));
                    if (D(v, "QtyReceived") < used) err.Add(N(used) + " has already been used from this lot; the quantity cannot be less.");
                }
                break;
            }

            case "ReagentUsage":
            {
                var lot = Db.Query(@"SELECT l.ReagentName, l.LotNo, l.ReceivedDate, l.EffectiveExpiry, l.Unit,
                                            l.QtyReceived - ISNULL((SELECT SUM(Quantity) FROM dbo.ReagentUsage WHERE LotId = l.LotId AND UsageId <> @id), 0) AS Balance
                                     FROM dbo.ReagentLots l WHERE l.LotId = @l", Db.P("@l", I(v, "LotId")), Db.P("@id", id));
                if (lot.Rows.Count == 0) { err.Add("The chosen reagent lot no longer exists."); break; }
                var r = lot.Rows[0];
                DateTime use = Convert.ToDateTime(V(v, "UseDate"), Inv).Date;
                DateTime expiry = Convert.ToDateTime(r["EffectiveExpiry"], Inv).Date;
                string name = r["ReagentName"] + " lot " + r["LotNo"];
                if (use > expiry) err.Add(name + " expired on " + Day(expiry) + " and must not be used. Discard it and use a new lot.");
                if (use < Convert.ToDateTime(r["ReceivedDate"], Inv).Date) err.Add("The date is before " + name + " was received.");
                decimal bal = Convert.ToDecimal(r["Balance"], Inv);
                if (D(v, "Quantity") > bal) err.Add("Only " + N(bal) + " " + r["Unit"] + " of " + name + " is left.");
                break;
            }

            case "MeterReadings":
            {
                if (Convert.ToBoolean(V(v, "MeterReset") ?? false)) break;
                int meter = I(v, "MeterId");
                DateTime dt = Convert.ToDateTime(V(v, "ReadingDate"), Inv).Date;
                decimal reading = D(v, "ReadingKwh");
                var prev = Db.Query("SELECT TOP 1 ReadingDate, ReadingKwh FROM dbo.MeterReadings WHERE MeterId = @m AND ReadingDate < @d AND ReadingId <> @id ORDER BY ReadingDate DESC",
                                    Db.P("@m", meter), Db.P("@d", dt), Db.P("@id", id));
                if (prev.Rows.Count > 0 && reading < Convert.ToDecimal(prev.Rows[0]["ReadingKwh"], Inv))
                    err.Add("Reading " + N(reading) + " is lower than the previous reading " + N(Convert.ToDecimal(prev.Rows[0]["ReadingKwh"], Inv)) +
                            " on " + Day(Convert.ToDateTime(prev.Rows[0]["ReadingDate"], Inv)) + ". If the meter was replaced or rolled over, tick 'Meter replaced / reset to zero'.");
                var next = Db.Query("SELECT TOP 1 ReadingDate, ReadingKwh, MeterReset FROM dbo.MeterReadings WHERE MeterId = @m AND ReadingDate > @d AND ReadingId <> @id ORDER BY ReadingDate",
                                    Db.P("@m", meter), Db.P("@d", dt), Db.P("@id", id));
                if (next.Rows.Count > 0 && !Convert.ToBoolean(next.Rows[0]["MeterReset"]) && reading > Convert.ToDecimal(next.Rows[0]["ReadingKwh"], Inv))
                    err.Add("Reading " + N(reading) + " is higher than the later reading " + N(Convert.ToDecimal(next.Rows[0]["ReadingKwh"], Inv)) +
                            " on " + Day(Convert.ToDateTime(next.Rows[0]["ReadingDate"], Inv)) + ".");
                break;
            }

            case "DGLogs":
            {
                int gen = I(v, "GeneratorId");
                if (Convert.ToString(Db.Scalar("SELECT SourceType FROM dbo.Generators WHERE GeneratorId = @g", Db.P("@g", gen))) != "DG Set")
                { err.Add("Choose a DG set, not a solar plant."); break; }
                var last = Db.Query(@"SELECT TOP 1 LogDate, HourMeterEnd FROM dbo.DGLogs
                                      WHERE GeneratorId = @g AND DGLogId <> @id AND (LogDate < @d OR (LogDate = @d AND DGLogId < @id2))
                                      ORDER BY LogDate DESC, DGLogId DESC",
                                    Db.P("@g", gen), Db.P("@id", id), Db.P("@d", V(v, "LogDate")), Db.P("@id2", id == 0 ? int.MaxValue : id));
                if (last.Rows.Count > 0 && D(v, "HourMeterStart") < Convert.ToDecimal(last.Rows[0]["HourMeterEnd"], Inv))
                    err.Add("Hour meter start " + N(D(v, "HourMeterStart")) + " is below the last recorded end reading " +
                            N(Convert.ToDecimal(last.Rows[0]["HourMeterEnd"], Inv)) + " on " + Day(Convert.ToDateTime(last.Rows[0]["LogDate"], Inv)) + ".");
                break;
            }

            case "SolarLogs":
            {
                if (Convert.ToString(Db.Scalar("SELECT SourceType FROM dbo.Generators WHERE GeneratorId = @g", Db.P("@g", I(v, "GeneratorId")))) != "Solar Plant")
                    err.Add("Choose a solar plant, not a DG set.");
                if (V(v, "ExportKwh") != null && D(v, "ExportKwh") > D(v, "GenerationKwh"))
                    err.Add("Exported kWh cannot be more than the generation.");
                break;
            }
        }
    }

    /// <summary>
    /// Sample Register: keeps only the source fields that match the source type, checks them,
    /// fills the batch from the tank / barrel / run, and numbers the sample if no ID was typed.
    /// </summary>
    static void ValidateSample(int id, Dictionary<string, object> v, List<string> err)
    {
        string src = S(v, "SourceType");
        if (src != "Vine Row") Clear(v, "SectionId", "RowId");
        if (src != "Tank" && src != "Barrel") Clear(v, "VesselId");
        if (src != "Bottle") Clear(v, "RunId");

        if (src == "Vine Row")
        {
            if (V(v, "SectionId") == null || V(v, "RowId") == null) { err.Add("Choose the section and row the sample was taken from."); return; }
            int sec = Convert.ToInt32(Db.Scalar("SELECT SectionId FROM dbo.VineyardRows WHERE RowId = @r", Db.P("@r", I(v, "RowId"))));
            if (sec != I(v, "SectionId")) err.Add("That row is not in the chosen section.");
        }
        else if (src == "Tank" || src == "Barrel")
        {
            if (V(v, "VesselId") == null) { err.Add("Choose the " + src.ToLowerInvariant() + " the sample was taken from."); return; }
            var ves = Db.Query("SELECT VesselCode, VesselType, CurrentLitres, CurrentBatch FROM dbo.vw_VesselStatus WHERE VesselId = @v", Db.P("@v", I(v, "VesselId")));
            if (ves.Rows.Count == 0) { err.Add("The chosen vessel no longer exists."); return; }
            bool barrel = Convert.ToString(ves.Rows[0]["VesselType"]) == "Oak Barrel";
            if (src == "Barrel" && !barrel) err.Add(ves.Rows[0]["VesselCode"] + " is not a barrel. Choose Source = Tank.");
            if (src == "Tank" && barrel) err.Add(ves.Rows[0]["VesselCode"] + " is a barrel. Choose Source = Barrel.");
            if (V(v, "BatchId") == null && !(ves.Rows[0]["CurrentBatch"] is DBNull))
            {
                object b = Db.Scalar("SELECT BatchId FROM dbo.Batches WHERE BatchCode = @c", Db.P("@c", ves.Rows[0]["CurrentBatch"]));
                if (b != null) v["BatchId"] = Convert.ToInt32(b, Inv);
            }
        }
        else if (src == "Bottle")
        {
            if (V(v, "RunId") == null) { err.Add("Choose the bottling run the bottle came from."); return; }
            int runBatch = Convert.ToInt32(Db.Scalar("SELECT BatchId FROM dbo.BottlingRuns WHERE RunId = @r", Db.P("@r", I(v, "RunId"))));
            if (V(v, "BatchId") == null) v["BatchId"] = runBatch;
            else if (I(v, "BatchId") != runBatch) err.Add("That bottling run is from a different batch. Leave Batch blank to take it from the run.");
        }

        if (err.Count == 0 && string.IsNullOrWhiteSpace(S(v, "SampleCode")))
        {
            DateTime at = V(v, "SampledAt") == null ? DateTime.Now : Convert.ToDateTime(V(v, "SampledAt"), Inv);
            string prefix = "SMP-" + at.Year.ToString(Inv) + "-";
            object max = Db.Scalar(@"SELECT MAX(TRY_CAST(SUBSTRING(SampleCode, LEN(@p) + 1, 10) AS INT)) FROM dbo.Samples
                                     WHERE SampleCode LIKE @p + '%' AND SampleId <> @id", Db.P("@p", prefix), Db.P("@id", id));
            int next = (max == null ? 0 : Convert.ToInt32(max, Inv)) + 1;
            v["SampleCode"] = prefix + next.ToString("0000", Inv);
        }
    }

    public static void ValidateDelete(EntityDef e, int id, List<string> err)
    {
        if (e.Name == "Dispatches" && !Auth.IsAdmin)
        {
            string status = Convert.ToString(Db.Scalar("SELECT ApprovalStatus FROM dbo.Dispatches WHERE DispatchId = @id", Db.P("@id", id)));
            if (status == "Approved") err.Add("Approved dispatches can only be deleted by an Admin.");
        }
        if (e.Name == "Users")
        {
            string name = Convert.ToString(Db.Scalar("SELECT Username FROM dbo.Users WHERE UserId = @id", Db.P("@id", id)));
            if (string.Equals(name, Auth.UserName, StringComparison.OrdinalIgnoreCase)) err.Add("You cannot delete your own account.");
        }
    }
}
