/** VrelonCrypto TypeScript / WASM API Definitions */
export type VrelonCryptoEventName = "policy_violation" | "audit_event" | "property_changed";

export interface CryptoPolicySession {
  readonly version: string;
  on(event: VrelonCryptoEventName, handler: (payload: Record<string, unknown>) => void): void;
  setProfile(profile: "REGULATORY_BSI" | "REGULATORY_NIST" | "PQ_HYBRID" | "PQ_REQUIRED" | string): void;
  isApproved(algorithm: string, operation?: string): boolean;
  sha256(data: Uint8Array): Uint8Array;
  close(): void;
}
