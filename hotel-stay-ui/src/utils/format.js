export function formatCurrency(amount) {
  return new Intl.NumberFormat('en-IN', { style: 'currency', currency: 'INR' }).format(amount)
}

export function formatCancellationPolicy(policy) {
  if (!policy) return ''
  if (policy.type === 'NonRefundable') return 'Non-refundable'
  return `Free cancellation until ${policy.cutoffHoursBeforeCheckIn}h before check-in`
}
