#if FAULTS
namespace Ink;
internal static class InputFaults{
 public static bool IgnoreOffset=>Faults.Is("mapping ignores the canvas offset in both directions");
}
#endif
