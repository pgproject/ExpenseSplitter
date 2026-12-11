
export function getUserName(
  firstName: string | null,
  lastName: string | null,
  email: string
): string {
  return [firstName, lastName]
    .filter((name) => name?.trim())
    .join(" ") || email;
}
