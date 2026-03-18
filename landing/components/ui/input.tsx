import { cn } from "@/lib/cn";
import {
  InputHTMLAttributes,
  SelectHTMLAttributes,
  LabelHTMLAttributes,
  forwardRef,
} from "react";

const inputBase =
  "w-full rounded-lg border border-slate-300 bg-white px-4 py-3 text-base text-slate-800 placeholder:text-slate-400 transition-colors focus:border-primary-500 focus:outline-none focus:ring-2 focus:ring-primary-500/20 disabled:cursor-not-allowed disabled:opacity-50";

const Input = forwardRef<HTMLInputElement, InputHTMLAttributes<HTMLInputElement>>(
  ({ className, ...props }, ref) => (
    <input ref={ref} className={cn(inputBase, className)} {...props} />
  )
);
Input.displayName = "Input";

const Select = forwardRef<HTMLSelectElement, SelectHTMLAttributes<HTMLSelectElement>>(
  ({ className, children, ...props }, ref) => (
    <select
      ref={ref}
      className={cn(inputBase, "appearance-none bg-no-repeat bg-[length:16px_16px] bg-[right_12px_center] bg-[url('data:image/svg+xml;charset=utf-8,%3Csvg%20xmlns%3D%22http%3A%2F%2Fwww.w3.org%2F2000%2Fsvg%22%20width%3D%2216%22%20height%3D%2216%22%20fill%3D%22%2364748b%22%20viewBox%3D%220%200%2016%2016%22%3E%3Cpath%20d%3D%22M8%2011.4L2.6%206%204%204.6l4%204%204-4L13.4%206z%22%2F%3E%3C%2Fsvg%3E')]", "pr-10", className)}
      {...props}
    >
      {children}
    </select>
  )
);
Select.displayName = "Select";

interface CheckboxProps extends InputHTMLAttributes<HTMLInputElement> {
  label: string;
}

const Checkbox = forwardRef<HTMLInputElement, CheckboxProps>(
  ({ className, label, id, ...props }, ref) => (
    <label
      htmlFor={id}
      className={cn("flex items-start gap-3 cursor-pointer select-none", className)}
    >
      <input
        ref={ref}
        type="checkbox"
        id={id}
        className="mt-0.5 h-5 w-5 shrink-0 rounded border-slate-300 text-primary-600 focus:ring-primary-500"
        {...props}
      />
      <span className="text-sm text-slate-600 leading-snug">{label}</span>
    </label>
  )
);
Checkbox.displayName = "Checkbox";

const Label = forwardRef<HTMLLabelElement, LabelHTMLAttributes<HTMLLabelElement>>(
  ({ className, ...props }, ref) => (
    <label
      ref={ref}
      className={cn("block text-sm font-medium text-slate-700 mb-1.5", className)}
      {...props}
    />
  )
);
Label.displayName = "Label";

interface FieldErrorProps {
  message?: string;
}

function FieldError({ message }: FieldErrorProps) {
  if (!message) return null;
  return <p className="mt-1.5 text-sm text-red-600">{message}</p>;
}

export { Input, Select, Checkbox, Label, FieldError };
