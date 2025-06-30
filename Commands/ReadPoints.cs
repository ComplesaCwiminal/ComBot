using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Text.Json;
public class ReadPoints : Command
{
    public override string[] Names => new string[] { "readpoints", "readbasedpoints" };
    public override string[] Arguments => new string[] { "user", "string" };
    public override string[] ArgumentDesc => new string[] { "USER", "The type of points to be read" };
    public override string Description => "reads based points from a user, but I got bored of databases so it's just stored in json (SHHHH).";

    public override void Run(params string[] args)
    {
        string pointType = args[2].ToLower();
        string dbLoc = "PointsDatabase.json";
        Dictionary<ulong, PointUser> pointsPrev;
        try
        {
            var sr = new StreamReader(dbLoc);
            var asd = sr.ReadToEnd();
            sr.Close();
            pointsPrev = JsonConvert.DeserializeObject<Dictionary<ulong, PointUser>>(asd);

        } catch (Exception ex)
        {
            Log("Lmao we failed entierly " + ex.Message);
            return;
        }
        pointsPrev.TryGetValue(ulong.Parse(args[1]), out var point);
        point.pointDictionary.TryGetValue(pointType, out var pointAmnt);
        Log("User " + client.GetUser(ulong.Parse(args[1])) + " has " + pointAmnt + " " + pointType + " points.");
    }

}