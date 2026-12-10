export interface LoginResponse {
  token: string;
  userId: string;
  userCode: string;
  email: string;
  role: string;
  expiresAt: string;
}