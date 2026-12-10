import type { z } from "zod";
import type { createTradeSchema } from "./createTradeSchema";

/** Validated create-form values. */
export type CreateTradeFormValues = z.infer<typeof createTradeSchema>;
