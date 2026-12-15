// Independent numeric oracle from the guide's coverage and alpha equations.
import { writeFileSync } from "node:fs";
const alpha = [];
for (let y = 0; y < 32; y++) for (let x = 0; x < 32; x++) {
  const distance = Math.hypot(x + 0.5 - 15.375, y + 0.5 - 17.125);
  alpha.push(Math.round(255 * Math.min(1, Math.max(0, 8 - distance))));
}
writeFileSync(new URL("coverage.json",import.meta.url), JSON.stringify(alpha)+"\n");
