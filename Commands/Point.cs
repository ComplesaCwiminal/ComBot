using Newtonsoft.Json;

internal class PointUser
{
    public Dictionary<string, int> pointDictionary {get;set;}
    public string userName { get; set; }

    public void addPoints(string pointType, int amountToAdd)
    {
        pointDictionary.TryGetValue(pointType, out var ptAmnt);
        if(ptAmnt != null)
        {
            pointDictionary.Remove(pointType);
            pointDictionary.Add(pointType, (amountToAdd + ptAmnt));
        } else
        {
            pointDictionary.Add(pointType, amountToAdd);
        }
         
    }

    public Dictionary<string, int> toDictionary(List<int> pAmnt,List<string> pName)
    {
        Dictionary<string, int> dic = new Dictionary<string, int>();
        for(int i = 0; i < pName.Count; i++)
        {
            dic.Add(pName[i], pAmnt[i]);
        }
        return dic;
    }

}