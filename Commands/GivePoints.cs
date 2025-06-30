using Microsoft.Extensions.Options;
using Newtonsoft.Json;
public class GivePoints : Command
{
    public override string[] Names => new string[] { "givepoints", "givebasedpoints" };
    public override string[] Arguments => new string[] { "user", "int", "string" };
    public override string[] ArgumentDesc => new string[] { "USER", "The amount of points to be given", "The type of point to be given" };
    public override string Description => "Gives based points to a user, but I got bored of databases so it's just stored in json (SHHHH).";

    public override void Run(params string[] args)
    {
        var pointType = args[3].ToLower();
        //Stream fileStream;
        string dbLoc = "PointsDatabase.json";
        // var fileStream = File.Open(dbLoc, FileMode.OpenOrCreate);
        Dictionary<ulong, PointUser> pointsPrev;
        try
        {
            var sr = new StreamReader(dbLoc);
            var asd = sr.ReadToEnd();
            sr.Close();
            pointsPrev = JsonConvert.DeserializeObject<Dictionary<ulong,PointUser>>(asd);

        }
        catch (Exception ex)
        {
            pointsPrev = new Dictionary<ulong, PointUser>();
        }
        PointUser user = null;
        //fileStream.Close();
        if (pointsPrev != null)
        {
            pointsPrev.TryGetValue(ulong.Parse(args[1]), out user);

            if (user == null)
            {
                var dict = new Dictionary<string, int>();
                dict.Add(pointType, int.Parse(args[2]));
                var pUser = new PointUser();
                pUser.pointDictionary = dict;
                pUser.userName = client.GetUser(ulong.Parse(args[1])).Username;
                pointsPrev.Add(ulong.Parse(args[1]), pUser);
            } else
            {
                user.addPoints(pointType, int.Parse(args[2]));
            }
        }
        else
        {
            var dict = new Dictionary<string, int>();
            dict.Add(pointType, int.Parse(args[2]));
            var pUser = new PointUser();
            pUser.pointDictionary = dict;
            pUser.userName = client.GetUser(ulong.Parse(args[1])).Username;
            pointsPrev = new Dictionary<ulong, PointUser>();
            pointsPrev.Add(ulong.Parse(args[1]), pUser);
        }
        //pointsList.RemoveAt(0);
        var json = JsonConvert.SerializeObject(pointsPrev);
        File.WriteAllText(dbLoc, json);
    }

}