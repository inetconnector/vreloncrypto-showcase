#include <iostream>
#include <vector>
#include "vreloncrypto.h"

int main() {
    std::vector<uint8_t> pk(CC_X25519_MLKEM768_PK_BYTES), sk(CC_X25519_MLKEM768_SK_BYTES);
    int rc = vreloncrypto_x25519_mlkem768_keygen(pk.data(), pk.size(), sk.data(), sk.size());
    std::cout << "VrelonCrypto C++ Hybrid X25519+ML-KEM-768 KeyGen rc=" << rc << " (pk=" << pk.size() << " B)\n";
    return 0;
}
