export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  expiresIn: number;
}

export interface RegisterRequest {
  email: string;
  password: string;
  name?: string;
  age?: number;
  gender?: string;
  location?: string;
  education?: string;
}

export interface RegisterResponse {
  id: number;
  email: string;
  name: string;
  createdAt: string;
}
