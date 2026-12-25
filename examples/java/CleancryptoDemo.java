import java.nio.file.Files;
import java.nio.file.Path;

/**
 * VrelonCrypto — Java Enterprise Integration Example (JNI / FFM Ready, Zero External JARs).
 */
public class CleancryptoDemo {
    public static void main(String[] args) {
        String lib = System.getenv().getOrDefault("RENDERLABELS_SDK_LIB", "vreloncrypto_ffi");
        System.out.println("VrelonCrypto Java Demo | Target native library: " + lib);
        System.out.println("Native C-ABI entrypoint: vreloncrypto_abi_version() | Exists locally: " + Files.exists(Path.of(lib)));
    }
}
