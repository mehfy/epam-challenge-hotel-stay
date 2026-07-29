import { useState } from 'react'
import { formatCancellationPolicy, formatCurrency } from '../utils/format.js'
import { inputClass, labelClass, primaryButtonClass } from '../utils/ui.js'

function ReservationForm({ offer, destination, isInternational, onSubmit, onBack, errorMessage }) {
  const [guestName, setGuestName] = useState('')
  const [documentType, setDocumentType] = useState('Passport')
  const [documentNumber, setDocumentNumber] = useState('')
  const [submitting, setSubmitting] = useState(false)

  const showDocumentWarning = isInternational && documentType === 'NationalId'

  const handleSubmit = async (event) => {
    event.preventDefault()
    setSubmitting(true)
    try {
      await onSubmit({ guestName, documentType, documentNumber })
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <div className="w-full max-w-md">
      <button
        type="button"
        onClick={onBack}
        className="mb-4 text-sm font-medium text-violet-600 hover:text-violet-700 dark:text-violet-400 dark:hover:text-violet-300"
      >
        &larr; Back to results
      </button>

      <div className="mb-5 rounded-xl border border-slate-200 bg-white p-4 dark:border-slate-700 dark:bg-slate-800">
        <h2 className="text-base font-semibold text-slate-900 dark:text-white">
          {offer.roomType} · {offer.providerName}
        </h2>
        <p className="mt-1 text-sm text-slate-500 dark:text-slate-400">{destination}</p>
        <p className="mt-2 text-xl font-bold text-slate-900 dark:text-white">{formatCurrency(offer.totalPrice)}</p>
        <p className="mt-1 text-sm text-slate-500 dark:text-slate-400">
          {formatCancellationPolicy(offer.cancellationPolicy)}
        </p>
      </div>

      <form
        onSubmit={handleSubmit}
        className="flex flex-col gap-4 rounded-xl border border-slate-200 bg-white p-6 shadow-sm dark:border-slate-700 dark:bg-slate-800"
      >
        <div className="flex flex-col gap-1.5">
          <label htmlFor="guestName" className={labelClass}>
            Guest name
          </label>
          <input
            id="guestName"
            type="text"
            required
            value={guestName}
            onChange={(e) => setGuestName(e.target.value)}
            className={inputClass}
          />
        </div>

        <div className="flex flex-col gap-1.5">
          <label htmlFor="documentType" className={labelClass}>
            Document type
          </label>
          <select
            id="documentType"
            value={documentType}
            onChange={(e) => setDocumentType(e.target.value)}
            className={inputClass}
          >
            <option value="Passport">Passport</option>
            <option value="NationalId">National ID</option>
          </select>
        </div>

        {showDocumentWarning && (
          <p
            role="alert"
            className="rounded-lg border border-amber-200 bg-amber-50 px-3 py-2 text-sm text-amber-700 dark:border-amber-900 dark:bg-amber-950 dark:text-amber-300"
          >
            {destination} requires a passport. You can still submit, but the server will reject a National ID
            for this destination.
          </p>
        )}

        <div className="flex flex-col gap-1.5">
          <label htmlFor="documentNumber" className={labelClass}>
            Document number
          </label>
          <input
            id="documentNumber"
            type="text"
            required
            value={documentNumber}
            onChange={(e) => setDocumentNumber(e.target.value)}
            className={inputClass}
          />
        </div>

        {errorMessage && (
          <p role="alert" className="text-sm text-red-600 dark:text-red-400">
            {errorMessage}
          </p>
        )}

        <button type="submit" disabled={submitting} className={primaryButtonClass}>
          {submitting ? 'Reserving…' : 'Confirm reservation'}
        </button>
      </form>
    </div>
  )
}

export default ReservationForm
