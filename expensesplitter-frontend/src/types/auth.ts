export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  userId: string;
  email: string;
  role: number;
  accessToken: string;
}

export interface RegisterRequest {
  email: string;
  password: string;
  confirmPassword: string;
}

export interface RegisterResponse {
  userId: string;
}

export interface AuthUser {
  id: string;
  email: string;
  role: number;
  firstName: string | null;
  lastName: string | null;
  googleConnected: boolean;
}

export interface UpdateUserProfileRequest {
  firstName: string | null;
  lastName: string | null;
}