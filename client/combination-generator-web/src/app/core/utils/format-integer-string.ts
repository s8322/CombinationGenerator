/**
 * Formats a non-negative integer string with thousands separators.
 * Uses string manipulation only so values beyond Number.MAX_SAFE_INTEGER stay exact.
 */
export function formatIntegerString(value: string | null | undefined): string {
  if (value == null) {
    return '';
  }

  const trimmed = value.trim();
  if (trimmed === '') {
    return '';
  }

  if (!/^\d+$/.test(trimmed)) {
    return trimmed;
  }

  return trimmed.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
}
