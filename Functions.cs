using System.Text.Json;

public static class Functions
{
    public static data_t Resolve_data(string Pending_data)
    {
        using JsonDocument document = JsonDocument.Parse(Pending_data);
        JsonElement root = document.RootElement;
        string? type = root.GetProperty("type").GetString();
        string? id = root.GetProperty("id").GetString();
        string? sn = root.GetProperty("sn").GetString();
        string? power = root.GetProperty("power").GetString();
        string? state = root.GetProperty("state").GetString();
        string? time = root.GetProperty("time").GetString();
        data_t data = new data_t
        {
            type = type ?? "",
            id = id ?? "",
            sn = sn ?? "",
            power = power ?? "",
            state = state ?? "",
            time = time ?? ""
        };

        return data;
    }
}
