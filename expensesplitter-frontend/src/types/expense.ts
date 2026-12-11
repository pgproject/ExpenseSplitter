import type { Currency } from "./currency";

export interface CreateExpenseAllocationRequest {
  groupId: string;
  participantUserIds: string[];
}

export interface CreateExpenseRequest {
  name: string;
  amount: number;
  categoryId: string;
  currency: Currency | null;
  date: string | null;
  allocation: CreateExpenseAllocationRequest | null;
}

export interface UpdateExpenseRequest {
  id: string;
  newName: string;
  amount: number;
  categoryId: string;
  currency: Currency;
  newDate: string;
}

export interface RemoveExpenseRequest {
  id: string;
}

export interface CreateExpenseResponse {
  expenseId: string;
}

export interface UpdateExpenseResponse {
  id: string;
}

export interface RemoveExpenseResponse {
  id: string;
}

export interface GetExpensesResponse {
  expenseId: string;
  name: string;
  amount: number;
  categoryId: string;
  userIdAdded: string;
  userAddedFirstName: string | null;
  userAddedLastName: string | null;
  userAddedEmail: string;
  date: string;
  currency: Currency;
  allocations: ExpenseAllocationResponse[];
}

export interface ExpenseAllocationResponse {
  groupId: string;
  participantUserIds: string[];
}

export interface GroupBalancesResponse {
  groupId: string;
  balances: UserBalanceResponse[];
}

export interface UserBalanceResponse {
  userId: string;
  paid: number;
  owed: number;
  balance: number;
  currency: number;
  firstName: string | null;
  lastName: string | null;
  email: string;
}

export interface ExpenseDetailsResponse {
  expenseId: string;
  name: string;
  amount: number;
  categoryId: string;
  userIdAdded: string;
  userAddedFirstName: string | null;
  userAddedLastName: string | null;
  userAddedEmail: string;
  date: string;
  currency: Currency;
  participants: ExpenseParticipantResponse[];
}

export interface ExpenseParticipantResponse {
  userId: string;
  firstName: string | null;
  lastName: string | null;
  email: string;
  share: number;
}