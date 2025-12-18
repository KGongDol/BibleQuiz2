// WARNING: Do not modify! Generated file.

namespace UnityEngine.Purchasing.Security {
    public class GooglePlayTangle
    {
        private static byte[] data = System.Convert.FromBase64String("LR3ab8uBP/Y3KRpiQ+9eqeLoVnbpIbkB65wAZoDws1GL/MGIXzJakwGzMBMBPDc4G7d5t8Y8MDAwNDEyBwpDYRBuIy88uT+35l5ebZiefyzSZvucq3ZXmqcyUSln7DgMHqqXHx8SUivbcDOQdTgeqLZKZ5AOPpCzDvlldajvXYwyF/8pHwoYsmyad+nZKxeL1nvrJyzRGW0dpaqfRWqScW1K8TftZHdkFDPMRN/XAXVK9DvMzBzh794rlr4w5h6nRsFSdpP6JPpMPCFCiSt+3tDJ2llXe3YoOaqJBm/6bctT8aoKe8pSyFYKTJzb62BJiICrDH4r/A99iVRpVqRDE/5iIGuzMD4xAbMwOzOzMDAxgpYsTiT/csZALsT6FkFlDDMyMDEw");
        private static int[] order = new int[] { 7,6,7,7,12,9,7,10,12,11,12,13,13,13,14 };
        private static int key = 49;

        public static readonly bool IsPopulated = true;

        public static byte[] Data() {
        	if (IsPopulated == false)
        		return null;
            return Obfuscator.DeObfuscate(data, order, key);
        }
    }
}
