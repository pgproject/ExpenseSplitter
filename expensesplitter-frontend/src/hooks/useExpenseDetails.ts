
import { useRef, useState } from "react";

import { expenseService } from "../services/expenseService";
import type { ExpenseDetailsResponse } from "../types/expense";

interface UseExpenseDetailsResult {
  selectedExpense: ExpenseDetailsResponse | null;
  isLoadingDetails: boolean;
  detailsError: string | null;
  openExpenseDetails: (expenseId: string) => Promise<void>;
  closeExpenseDetails: () => void;
}

export function useExpenseDetails(
  groupId: string
): UseExpenseDetailsResult {
  const [selectedExpense, setSelectedExpense] =
    useState<ExpenseDetailsResponse | null>(null);

  const [isLoadingDetails, setIsLoadingDetails] = useState(false);
  const [detailsError, setDetailsError] = useState<string | null>(null);

  const requestId = useRef(0);

  async function openExpenseDetails(expenseId: string): Promise<void> {
    const currentRequestId = ++requestId.current;

    setIsLoadingDetails(true);
    setDetailsError(null);
    setSelectedExpense(null);

    try {
      const details = await expenseService.getDetails(groupId, expenseId);

      if (currentRequestId === requestId.current) {
        setSelectedExpense(details);
      }
    } catch {
      if (currentRequestId === requestId.current) {
        setDetailsError("Failed to load expense details.");
      }
    } finally {
      if (currentRequestId === requestId.current) {
        setIsLoadingDetails(false);
      }
    }
  }

  function closeExpenseDetails(): void {
    // Prevent an in-flight request from reopening the modal.
    requestId.current += 1;

    setSelectedExpense(null);
    setDetailsError(null);
    setIsLoadingDetails(false);
  }

  return {
    selectedExpense,
    isLoadingDetails,
    detailsError,
    openExpenseDetails,
    closeExpenseDetails,
  };
}
