# McRemote C# スターター（.NET 10 file-based apps）

`.csproj` ファイルを作らずに、[first.cs](first.cs) 1 ファイルだけを `dotnet run` して、**1個置く → 5段の柱を建てる → 空気（`air`）で消す**（マイクラ課題の入口）を体験するスターターです。

## 1. 準備

[開発を始める](../README.md#開発を始める)に従って `mise` と `.NET 10 SDK` を用意します。接続先サーバー（Paper + McRemote、または.NET箱庭・Python箱庭などの箱庭サーバー）を別途起動しておきます。

## 2. 実行する

リポジトリの根から、接続したいサーバーに合わせて実行します。

```sh
# 1. ローカルの Paper + McRemote サーバー（既定: 127.0.0.1:25575）
mise exec -- dotnet run starter/first.cs

# 2. ローカルの .NET箱庭（LAN）または Python箱庭サーバー（127.0.0.1:25585）
MC_REMOTE_PORT=25585 mise exec -- dotnet run starter/first.cs

# 3. 公式.NET箱庭サーバー（dotnet-sb.mc-remote.com:25586）
MC_REMOTE_HOST=dotnet-sb.mc-remote.com MC_REMOTE_PORT=25586 mise exec -- dotnet run starter/first.cs

# 4. 公式マイクラ箱庭サーバー（sb.mc-remote.com:25575）
MC_REMOTE_HOST=sb.mc-remote.com MC_REMOTE_PORT=25575 mise exec -- dotnet run starter/first.cs
```

初回は画面に `/mcremote pair NNN-NNN` が表示されます。Minecraft または参加アプリ（Unity Webアプリ等）のチャットで実行すると、承認後に自動で接続が進みます。

既定では、シーランタン 1 個と金の柱 5 段を置いたあと、Enter 待ちで一度止まります。ワールド内で確認してから Enter を押すと、置いたブロックを `air` に置き換えて片付けます。ブロックをそのまま残したい場合は `-- --keep` を付けて実行してください。

```sh
mise exec -- dotnet run starter/first.cs -- --keep
```

## 3. 読み替えて試す

[first.cs](first.cs) をエディタで開き、まずは次の部分から書き換えてみてください。

- `"gold_block"` を別のブロック ID（例：`"diamond_block"`、`"oak_log"`）に変える
- `dy < 5` の回数を変えて柱の高さを変える
- `for` ループを外側にもう 1 つ足し、`dx` を変えて「並んだ柱」にしてみる

## 仕組みと注意

- **`first.cs` 先頭の 2 行**: `#:project` で `.csproj` なしのままこのリポジトリの Client Library を参照し、`#:property PublishAot=false` で `.NET 10` file-based apps 既定の NativeAOT（リフレクションベースの JSON と相性が悪く不要な警告の原因になる設定）をオフにしています。
- **変更範囲と片付け**: 建築原点から相対位置 `(5, y_sea + 5, 5)` と `(6, y_sea + 5..y_sea + 9, 5)` の **実ワールドのブロックを置換** します。空き地で試してください。片付けは置いた位置を `air` に戻すだけであり、元のブロックや周囲の変化まで完全復元する機能はありません（必要な場合は事前にバックアップを取ってください）。
- **接続先やトークン**: 接続先・ペアリング情報・token をソースコードや公開ログへ書き残さないでください。この作例は `NoCredentialStore` を使うため、再実行時は必要に応じて再度ペアリングします。
- **現在の検証状態**: 模擬 McRemote `24.0.0` サーバーで自動検証済みです。実 McRemote / 実.NET箱庭相手の `live-human` 確認は今後実施します。
