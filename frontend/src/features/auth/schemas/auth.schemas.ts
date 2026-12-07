import { z } from 'zod';

export const loginSchema = z.object({
  email: z.string().trim().min(1, 'Email is required').email('Enter a valid email address'),
  password: z.string().min(1, 'Password is required'),
});

export type LoginFormValues = z.infer<typeof loginSchema>;

export const registerSchema = z.object({
  email: z.string().trim().min(1, 'Email is required').email('Enter a valid email address'),
  password: z
    .string()
    .min(8, 'Password must be at least 8 characters')
    .regex(/[A-Z]/, 'Password must include an uppercase letter')
    .regex(/[a-z]/, 'Password must include a lowercase letter')
    .regex(/[0-9]/, 'Password must include a digit')
    .regex(/[^a-zA-Z0-9]/, 'Password must include a special character'),
  name: z.string().trim().max(150).optional(),
  age: z
    .union([z.coerce.number().int().min(18, 'Minimum age is 18').max(100, 'Maximum age is 100'), z.literal('')])
    .optional(),
  gender: z.string().optional(),
  location: z.string().trim().max(120).optional(),
  education: z.string().optional(),
});

export type RegisterFormValues = z.infer<typeof registerSchema>;
