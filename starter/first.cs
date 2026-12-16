#:project ../src/MinecraftRemote.Client/MinecraftRemote.Client.csproj
#:property PublishAot=false

using System.Globalization;
using Code2Create.MinecraftRemote.Client;
using Newtonsoft.Json;

// 接続先（環境変数 MC_REMOTE_HOST / MC_REMOTE_PORT で切り替えられます）
// - ローカル Paper サーバー（既定）:                  127.0.0.1 : 25575
// - ローカル箱庭サーバー（.NET箱庭 LAN / Python箱庭）: 127.0.0.1 : 25585
// - 公式マイクラ箱庭サーバー:                         sb.mc-remote.com : 25575
// - 公式.NET箱庭サーバー:                             dotnet-sb.mc-remote.com : 25586
string host = Environment.GetEnvironmentVariable("MC_REMOTE_HOST") ?? "127.0.0.1";
int port = Environment.GetEnvironmentVariable("MC_REMOTE_PORT") is string rawPort && rawPort.Length > 0
    ? int.Parse(rawPort, CultureInfo.InvariantCulture)
    : 25575;

bool keepBlocks = args.Contains("--keep");
bool autoClean = args.Contains("--auto-clean");

using var shutdown = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; shutdown.Cancel(); };

var options = new ClientOptions(
    host,
    port,
    identity: new ClientIdentity("csharp-file-starter", "2400.0.0"));

Console.WriteLine($"接続先: {host}:{port} (建築原点: server default)");

await using var mc = await MinecraftClient.ConnectAsync(
    options,
    credentialStore: new NoCredentialStore(),
    onPairing: (prompt, _) =>
    {
        Console.WriteLine("Minecraft または参加アプリ（Unity Webアプリ等）のチャットで次を実行してください（承認されると自動で進みます）:");
        Console.WriteLine(prompt.Command);
        return Task.CompletedTask;
    },
    cancellationToken: shutdown.Token);

int ySea = (int?)mc.Hello.Json["world_constants"]?["y_sea"] ?? 62;
int yBase = ySea + 5;
string serverName = (string?)mc.Hello.Json["server"]?["name"] ?? "McRemote";
string serverVersion = (string?)mc.Hello.Json["server"]?["version"] ?? "-";

Console.WriteLine($"接続完了: {serverName} ({serverVersion}), MC {mc.Hello.MinecraftVersion}, protocol {mc.Hello.Protocol}");
Console.WriteLine($"確定した建築基準: {mc.Hello.Dimension} origin=({string.Join(", ", mc.Hello.Origin)}), y_sea={ySea}, yBase={yBase}");

// 1. 1個置いて、読み戻して確かめる（マイクラ課題の入口①）
await mc.SetBlockAsync(5, yBase, 5, new BlockSpec("sea_lantern"), shutdown.Token);
BlockValue placed = await mc.GetBlockAsync(5, yBase, 5, shutdown.Token);
Console.WriteLine($"[1/3] 1個設置・読み戻し: (5, {yBase}, 5) -> {placed.BlockId} state={placed.State.ToString(Formatting.None)}");
await Task.Delay(400, shutdown.Token);

// 2. 繰り返しで「柱」を建てる（マイクラ課題の入口②）
for (int dy = 0; dy < 5; dy++)
{
    await mc.SetBlockAsync(6, yBase + dy, 5, new BlockSpec("gold_block"), shutdown.Token);
    await Task.Delay(250, shutdown.Token);
}
Console.WriteLine($"[2/3] 5段の金の柱を設置: (6, {yBase}..{yBase + 4}, 5)");

if (keepBlocks)
{
    Console.WriteLine("--keep が指定されたため、ブロックを残して終了します。");
}
else
{
    if (!autoClean && !Console.IsInputRedirected)
    {
        Console.WriteLine("ワールドでブロックを確認したら、Enter を押すと空気（air）を置いて片付けます（残す場合は -- --keep を付けて実行）...");
        await Console.In.ReadLineAsync(shutdown.Token);
    }
    else
    {
        await Task.Delay(300, shutdown.Token);
    }

    // 3. 「空気（air）」を置いて消す（片付け）
    for (int dy = 4; dy >= 0; dy--)
    {
        await mc.SetBlockAsync(6, yBase + dy, 5, new BlockSpec("air"), shutdown.Token);
        await Task.Delay(150, shutdown.Token);
    }
    await mc.SetBlockAsync(5, yBase, 5, new BlockSpec("air"), shutdown.Token);
    Console.WriteLine("[3/3] 空気（air）を置いて片付けました。");
}

await mc.CloseAsync();
