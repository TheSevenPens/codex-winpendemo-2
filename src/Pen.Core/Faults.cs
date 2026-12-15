#if FAULTS
namespace Ink;
public static class Faults{
 public static readonly string? Active=Environment.GetEnvironmentVariable("PEN_FAULT");
 public static bool Is(string name)=>Active==name;
}
#endif
