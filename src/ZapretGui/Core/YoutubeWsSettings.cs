namespace ZapretGui.Core;

public static class YoutubeWsSettings
{
    public static IReadOnlyList<string> Modes { get; } = ["disabled", "ws-fake", "ws-disorder", "ws-disorder2"];

    public static string Load(string file)
    {
        if (!File.Exists(file)) return "ws-disorder";
        return File.ReadLines(file)
            .Where(line => line.StartsWith("mode=", StringComparison.OrdinalIgnoreCase))
            .Select(line => line["mode=".Length..].ToLowerInvariant())
            .LastOrDefault(Modes.Contains) ?? "disabled";
    }

    public static void Save(string file, string mode)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, $"mode={mode}\n");
    }

    public static void AddVariables(string file, string luaDir, Dictionary<string, string> vars)
    {
        var mode = Load(file);
        vars["YoutubeWSOptions"] = "";
        vars["YoutubeWSProfile"] = "";
        if (mode == "disabled") return;

        var actions = mode switch
        {
            "ws-fake" => "--lua-desync=fake:blob=gz:tcp_seq=-10000:tcp_ack=-66000:ip_id=zero:repeats=5 --lua-desync=multidisorder:pos=1,midsld:ip_id=zero",
            "ws-disorder2" => "--lua-desync=multidisorder:pos=1,sld+2,midsld+2,endhost-3:ip_id=zero",
            _ => "--lua-desync=multidisorder:pos=1,midsld-1:ip_id=zero",
        };
        var compensate = Path.Combine(luaDir, "wssize-compensate.lua");
        var retry = Path.Combine(luaDir, "wssize-retry.lua");
        vars["YoutubeWSOptions"] = $"--wf-tcp-empty=1 --ipcache-hostname=1 --lua-init=@\"{compensate}\" --lua-init=@\"{retry}\""
            + (mode == "ws-fake" ? " --blob=gz:0x00000000" : "");
        vars["YoutubeWSProfile"] = "--name=GooglevideoWS --filter-tcp=443 --hostlist-domains=googlevideo.com --payload=all "
            + "--in-range=-s1 --lua-desync=wssize_first_retry --lua-desync=wssize_compensate --in-range=x "
            + $"--lua-desync=wssize:wsize=1:scale=1 --payload=tls_client_hello {actions} --new";
    }
}
