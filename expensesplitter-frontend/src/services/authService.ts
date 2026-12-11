
import API_URL from "../config/api";

import type {
  LoginRequest,
  LoginResponse,
  RegisterRequest,
  RegisterResponse,
  AuthUser,
  UpdateUserProfileRequest,
} from "../types/auth";

const AUTH_ENDPOINT = `${API_URL}/api/Auth`;
const USERS_ENDPOINT = `${API_URL}/api/users`;

async function request<T>(
  url: string,
  options: RequestInit,
  errorMessage: string
): Promise<T> {
  const response = await fetch(url, options);

  if (!response.ok) {
    throw new Error(errorMessage);
  }

  return response.json();
}

export const authService = {
  async login(data: LoginRequest): Promise<LoginResponse> {
    return request(
      `${AUTH_ENDPOINT}/login`,
      {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
        },
        body: JSON.stringify(data),
      },
      "Nieprawidłowy email lub hasło."
    );
  },

  async register(data: RegisterRequest): Promise<RegisterResponse> {
    return request(
      `${AUTH_ENDPOINT}/register`,
      {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
        },
        body: JSON.stringify(data),
      },
      "Nie udało się utworzyć konta."
    );
  },

  async getCurrentUser(token: string): Promise<AuthUser> {
    const response = await request<{
      userId: string;
      email: string;
      role: number;
      firstName: string | null;
      lastName: string | null;
      googleConnected: boolean;
    }>(
      `${USERS_ENDPOINT}/me`,
      {
        method: "GET",
        headers: {
          Authorization: `Bearer ${token}`,
        },
      },
      "Nie udało się pobrać danych użytkownika."
    );

    return {
      id: response.userId,
      email: response.email,
      role: response.role,
      firstName: response.firstName,
      lastName: response.lastName,
      googleConnected: response.googleConnected,
    };
  },

  async loginWithGoogle(idToken: string): Promise<LoginResponse> {
    return request(
      `${AUTH_ENDPOINT}/google`,
      {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
        },
        body: JSON.stringify({ idToken }),
      },
      "Nie udało się zalogować przez Google."
    );
  },

  async linkGoogleAccount(idToken: string, token: string): Promise<void> {
    const response = await fetch(`${AUTH_ENDPOINT}/link-google`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
        Authorization: `Bearer ${token}`,
      },
      body: JSON.stringify({ idToken }),
    });

    if (!response.ok) {
      throw new Error("Nie udało się połączyć konta Google.");
    }
  },

  async updateProfile(data: UpdateUserProfileRequest,token: string): Promise<AuthUser> {
    const response = await request<{
      userId: string;
      email: string;
      role: number;
      firstName: string | null;
      lastName: string | null;
      googleConnected: boolean;
    }>(
      `${USERS_ENDPOINT}/me`,
      {
        method: "PUT",
        headers: {
          "Content-Type": "application/json",
          Authorization: `Bearer ${token}`,
        },
        body: JSON.stringify(data),
      },
      "Nie udało się zaktualizować profilu."
    );

    return {
      id: response.userId,
      email: response.email,
      role: response.role,
      firstName: response.firstName,
      lastName: response.lastName,
      googleConnected: response.googleConnected,
    };
  },
};
