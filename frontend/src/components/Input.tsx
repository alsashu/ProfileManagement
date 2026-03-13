import { InputHTMLAttributes, forwardRef } from 'react'

interface InputProps extends InputHTMLAttributes<HTMLInputElement> {
  label?: string
  error?: string
}

const Input = forwardRef<HTMLInputElement, InputProps>(({ label, error, className = '', ...props }, ref) => (
  <div>
    {label && (
      <label className="block text-sm font-medium text-slate-700 dark:text-neutral-300 mb-1">{label}</label>
    )}
    <input
      ref={ref}
      className={`w-full rounded-lg border px-4 py-2 focus:outline-none focus:ring-2 focus:ring-primary-500 dark:bg-neutral-800 dark:text-white ${
        error ? 'border-red-300' : 'border-slate-200 dark:border-neutral-700'
      } ${className}`}
      {...props}
    />
    {error && <p className="mt-1 text-sm text-red-600">{error}</p>}
  </div>
))

Input.displayName = 'Input'
export default Input
