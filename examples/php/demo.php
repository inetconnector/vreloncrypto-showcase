<?php
declare(strict_types=1);
/**
 * VrelonCrypto — PHP 8.x FFI Integration Example (Zero Composer Dependencies).
 */
$libPath = getenv('RENDERLABELS_SDK_LIB') ?: './vreloncrypto_ffi.so';
if (!is_file($libPath)) {
    echo "VrelonCrypto PHP FFI Demo — Set RENDERLABELS_SDK_LIB to vreloncrypto_ffi.dll/.so\n";
    exit(0);
}
$ffi = FFI::cdef("const char* vreloncrypto_abi_version(void);", $libPath);
echo "VrelonCrypto Engine Version: " . FFI::string($ffi->vreloncrypto_abi_version()) . "\n";
