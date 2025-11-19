# Cardano Unity SDK -- Complete Developer Guide

A production‑ready **Unity SDK for Cardano**, designed for game
developers who want to integrate **wallets, transactions, NFTs, tokens,
smart contracts, and Hydra** directly into their Unity projects.

::: {align="center"}
`<img src="https://www.cardano2vn.io/_next/static/media/loading.db59b266.png" width="120" />`{=html}
:::

------------------------------------------------------------------------

## 🚀 Overview

**Cardano Unity SDK** brings the full power of Cardano blockchain into
Unity:

-   Connect and authenticate **wallets**
-   Read on-chain data (UTxOs, balances, assets)
-   Build & sign transactions
-   Mint NFTs / FT
-   Interact with **Plutus / Aiken** smart contracts
-   Support for **Hydra L2** (state channels)
-   Lightweight, modular, open-source

------------------------------------------------------------------------

## ✨ Features

### 🔹 Wallet Integration

-   Lace, Eternl, Yoroi, Typhon (via Wallet API)
-   Read assets, delegate stake, get addresses

### 🔹 Transaction Builder

-   Build and sign:
    -   ADA payments
    -   Multi‑Asset transactions
    -   NFT mint / burn
    -   Smart contract interactions

### 🔹 On‑Chain Queries

-   UTxO search
-   Token balances
-   Script data and datum fetching
-   CIP‑68 NFT metadata

### 🔹 Hydra L2 Support

-   Connect to Hydra node
-   Off-chain transactions
-   Submit & confirm Head events

### 🔹 Unity‑Native Architecture

-   C# API
-   Async/await based
-   ScriptableObject configuration
-   Works on: Windows, macOS, Linux, Android

------------------------------------------------------------------------

## 📦 Installation

### 1. Import via Git URL

Unity → *Package Manager* → *Add package from Git URL*:

    https://github.com/cardano2vn/cardano-unity-sdk.git

### 2. Or download `.unitypackage`

    Releases/ cardano-unity-sdk-x.x.x.unitypackage

------------------------------------------------------------------------

## 🛠 Setup

### 1. Create CardanoNetworkSettings

Unity → Right-click →\
**Create → Cardano → Network Settings**

Configure:

``` text
Network: preview / preprod / mainnet
Node Provider: Blockfrost / Koios / Custom
API Key: <your-key>
```

### 2. Initialize the SDK

``` csharp
using Cardano.Unity;

void Start()
{
    CardanoClient.Initialize();
}
```

------------------------------------------------------------------------

## 🪙 Example: Get Wallet Balance

``` csharp
var wallet = await CardanoWallet.Connect();

var balance = await wallet.GetAdaBalance();
Debug.Log($"Balance: {balance} ADA");
```

------------------------------------------------------------------------

## 💸 Example: Send ADA

``` csharp
var tx = await CardanoTx
    .Create()
    .PayToAddress("addr_test1...", 2000000) // 2 ADA
    .Build();

var signed = await wallet.Sign(tx);
var txHash = await CardanoClient.SubmitTx(signed);
```

------------------------------------------------------------------------

## 🧩 Example: Mint NFT (CIP‑68)

``` csharp
var mintTx = await Cip68
    .Mint("MyNFT", "ipfs://Qm...", 1)
    .Build();

var signed = await wallet.Sign(mintTx);
await CardanoClient.SubmitTx(signed);
```

------------------------------------------------------------------------

## ⚡ Hydra L2: Send Off‑Chain Transaction

``` csharp
var hydra = new HydraClient("ws://localhost:4001");

await hydra.OpenHead();

await hydra.SubmitTxOffChain(new
{
    from = "alice",
    to   = "bob",
    amount = 10
});
```

------------------------------------------------------------------------

## 📚 Documentation

-   Developer Docs → https://docs.cardano2vn.io/unity-sdk\
-   Samples → `/Samples/BasicWalletDemo`\
-   Hydra Examples → `/Samples/HydraDemo`

------------------------------------------------------------------------

## 🤝 Community

-   Telegram: https://t.me/cardano2vn\
-   Discord: https://discord.gg/cardano2vn\
-   YouTube Tutorials: https://youtube.com/@cardano2vn

------------------------------------------------------------------------

## 📝 License

MIT --- free for commercial & open‑source use.

------------------------------------------------------------------------

## ⭐ Support the SDK

Give a ⭐ on GitHub if the SDK helps your project!

------------------------------------------------------------------------

Made with ❤️ by **Cardano2VN**\
Empowering developers in Vietnam & worldwide.
