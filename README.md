<p align="right">
  <strong>🇺🇸 English</strong> · <a href="./README.de.md">🇩🇪 Deutsch</a>
</p>

# VrelonCrypto (`v1.0.0`) — Official Public Showcase

[![RenderLabels Suite](https://img.shields.io/badge/RenderLabels-SDK%20Suite-0f766e)](https://renderlabels.com/products/)
[![Version](https://img.shields.io/badge/Version-v1.0.0-0f4c81)](https://renderlabels.com/vreloncrypto/)
[![Rust](https://img.shields.io/badge/Core-Pure%20Rust-ea580c)](https://renderlabels.com/vreloncrypto/)
[![SBOM](https://img.shields.io/badge/BSI%20TR--03183--2-CycloneDX%201.6-047857)](https://renderlabels.com/sbom/vreloncrypto-1.0.0.cdx.json)
[![License](https://img.shields.io/badge/Demo%20Code-MIT-64748b)](./LICENSE)

> **Native Rust Post-Quantum Cryptography (FIPS 203/204/205), PQ/T Hybrids & CycloneDX 1.6 CBOM SDK**
>
> 🌐 **Product Page:** https://renderlabels.com/vreloncrypto/ · 📖 **Manual:** https://renderlabels.com/vreloncrypto/manual.html · 🧪 **Live WASM Playground:** https://renderlabels.com/vreloncrypto/#capabilities

![VrelonCrypto Preview](./samples/previews/preview.svg)

## Overview & Core Capabilities

- NIST FIPS 203 (ML-KEM-512/768/1024), FIPS 204 (ML-DSA-44/65/87 + context), FIPS 205 (all 12 SLH-DSA SHA2 & SHAKE parameter sets)
- Standardized PQ/T Hybrid KEMs: X25519MLKEM768, SecP256r1MLKEM768, SecP384r1MLKEM1024 (RFC 9954/10024) & SSH mlkem768x25519-sha256 (RFC 10042)
- Classical AEAD/KDF/Hash/Signature suite: AES-256-GCM, ChaCha20-Poly1305, SHA-2/3, SHAKE, HMAC, HKDF, Argon2id, Ed25519, X25519, P-256/P-384, RSA-PSS/OAEP
- Crypto-Agility Policy Engine (9 profiles incl. BSI TR-02102, NIST CNSA 2.0, ETSI, PQ_HYBRID, PQ_REQUIRED) with non-downgrade enforcement
- Multi-language Cryptographic Inventory Scanner, CycloneDX 1.6 CBOM, SPDX 2.3, air-gapped HTML CBOM & 10-part Quantum Migration Engine
- Panic-free X.509/DER/PEM inspector (RFC 9881/9935 PQC OIDs), Argon2id+AES-256-GCM encrypted key envelopes & FIPS 203 NTT/Barrett formal math verifier

- **Supported Platforms:** `win-x64, linux-x64, linux-arm64, macos-x64, macos-arm64`
- **Language Bindings:** `Rust, C, C++, C#/.NET, Python, Go, Node.js, CLI`
- **Offline Licensing:** RFC 8032 Ed25519 (`VRELONCRYPTO1.0-1....`) — zero phone-home, zero telemetry, 100% air-gap ready.

## Industry Use Cases & Enterprise Scenarios

| Industry / Use Case | Typical Production Workflow |
|---|---|
| **BSI / NIST PQC Migration** | ML-KEM-512/768/1024, ML-DSA-44/65/87 & all 12 SLH-DSA parameter sets |
| **Hybrid TLS & SSH Readiness** | X25519MLKEM768, SecP256r1MLKEM768 & SSH `mlkem768x25519-sha256` |
| **Automated CBOM Inventory** | Generate BSI TR-03183-2 / CycloneDX 1.6 Cryptographic Bills of Materials |
| **OpenSSL 3.5+ Interop** | Verified bidirectional ML-KEM-768 & ML-DSA-65 cross-verification |

## 60-Second Quickstart

```bash
# 1. Clone this showcase repository
git clone https://github.com/renderlabels/vreloncrypto-showcase.git
cd vreloncrypto-showcase

# 2. Download the official multi-architecture SDK archive from renderlabels.com
#    https://renderlabels.com/vreloncrypto/vreloncrypto-sdk-1.0.0.zip

# 3. Run the Python quickstart
python examples/python/quickstart.py

# 4. Run the enterprise scenario demo
python examples/scenarios/enterprise_scenario.py
```

## Integration Architecture

```mermaid
flowchart LR
  In["Synthetic Input<br/>samples/inputs/cbom_scan_policy.json"] --> App["Host Application<br/>Python / C# / Go / Rust / WASM"]
  App --> ABI["Stable C-ABI / WASM-ABI<br/>VrelonCrypto v1.0.0"]
  ABI --> Out["Deterministic Output<br/>SVG / PDF / JSON / Validation"]
```

See [docs/ARCHITECTURE.md](./docs/ARCHITECTURE.md) for integration details.

## Verified Benchmarks (`PRODUCT_REGISTRY.json`)

| Workload | Interface | p50 | p95 | Throughput |
|---|---|---:|---:|---:|
| ML-KEM-768 KeyGen / Encaps / Decaps | `vreloncrypto-cli (release, Win x64)` | 48.4 µs | 67.1 µs | **20,660 ops/s** |
| X25519MLKEM768 Hybrid KeyGen / Encaps / Decaps | `vreloncrypto-cli (release, Win x64)` | 109.0 µs | 115.6 µs | **9,175 ops/s** |
| ML-DSA-65 KeyGen / Sign / Verify | `vreloncrypto-cli (release, Win x64)` | 136.8 µs | 479.1 µs | **7,310 verify/s** |

## Standards, Conformance & Scope Boundaries

| Standard / Specification | Status |
|---|---|
| `NIST FIPS 203 (ML-KEM)` | Implemented / Profile Verified |
| `NIST FIPS 204 (ML-DSA)` | Implemented / Profile Verified |
| `NIST FIPS 205 (SLH-DSA)` | Implemented / Profile Verified |
| `IETF RFC 9881 / 9935 / 9954 / 10024 / 10042` | Implemented / Profile Verified |
| `BSI TR-02102 / NIST CSWP 39` | Implemented / Profile Verified |
| `CycloneDX 1.6 CBOM & SBOM` | Implemented / Profile Verified |

**Transparent Scope Boundaries:**
- Not formally FIPS 140-3 CMVP or BSI certified; independent third-party cryptography audit is tracked as external Gate 10.
- Experimental algorithms in NIST development (FIPS 206 FN-DSA, HQC) are intentionally excluded from production profiles.
- Native Rust & C ABI release; WebAssembly is intentionally not shipped due to browser CSPRNG, memory-zeroization, and side-channel constraints.

## Licensing, 14-Day Trial Key & Official Links

- **Showcase Demo Code in this Repo:** MIT License ([LICENSE](./LICENSE))
- **Commercial SDK Binaries & 14-Day Trial Key:** https://renderlabels.com/pricing.html
- **CycloneDX 1.6 SBOM:** https://renderlabels.com/sbom/vreloncrypto-1.0.0.cdx.json
- **Umbrella Suite Hub (All 12 SDKs):** https://github.com/renderlabels/renderlabels-suite-showcase
