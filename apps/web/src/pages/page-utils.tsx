import type { ReactNode } from "react";
import { AlertTriangle } from "lucide-react";
import { Badge } from "@/components/ui/badge";
import { Input } from "@/components/ui/input";
import { Skeleton } from "@/components/ui/skeleton";
import { Textarea } from "@/components/ui/textarea";
import { cn } from "@/lib/utils";

export function PageHeader({ title, description }: { title: string; description: string }) {
  return (
    <div className="mb-6 flex flex-col gap-2">
      <h1 className="text-2xl font-semibold tracking-normal">{title}</h1>
      <p className="max-w-3xl text-sm leading-6 text-muted-foreground">{description}</p>
    </div>
  );
}

export function StatusBadge({ value }: { value: string }) {
  const variant = value === "Verified" || value === "Completed" || value === "Published" ? "default" : value === "Draft" || value === "Requested" ? "warning" : "review";
  return <Badge variant={variant}>{value}</Badge>;
}

export function FormField({
  label,
  name,
  children,
  required,
}: {
  label: string;
  name: string;
  children?: ReactNode;
  required?: boolean;
}) {
  return (
    <label className="grid gap-2 text-sm font-medium" htmlFor={name}>
      {label}
      {children ?? <Input id={name} name={name} required={required} />}
    </label>
  );
}

export function TextareaField({ label, name, required }: { label: string; name: string; required?: boolean }) {
  return (
    <FormField label={label} name={name} required={required}>
      <Textarea id={name} name={name} required={required} />
    </FormField>
  );
}

export function SelectField({
  label,
  name,
  options,
  defaultValue,
}: {
  label: string;
  name: string;
  options: readonly string[];
  defaultValue: string;
}) {
  return (
    <FormField label={label} name={name}>
      <select
        id={name}
        name={name}
        defaultValue={defaultValue}
        className="h-10 rounded-md border border-input bg-background px-3 text-sm focus:outline-none focus:ring-2 focus:ring-ring"
      >
        {options.map((option) => (
          <option key={option} value={option}>
            {option}
          </option>
        ))}
      </select>
    </FormField>
  );
}

export function ErrorNotice({ error }: { error: unknown }) {
  if (!error) {
    return null;
  }

  const message = error instanceof Error ? error.message : "Unknown error";
  return (
    <div className="flex items-start gap-2 rounded-md border border-destructive/30 bg-destructive/5 p-3 text-sm text-destructive">
      <AlertTriangle className="mt-0.5 size-4 shrink-0" />
      <span className="line-clamp-4">{message}</span>
    </div>
  );
}

export function LoadingRows({ rows = 4 }: { rows?: number }) {
  return (
    <div className="grid gap-2">
      {Array.from({ length: rows }).map((_, index) => (
        <Skeleton key={index} className="h-10 w-full" />
      ))}
    </div>
  );
}

export function EmptyState({ children, className }: { children: ReactNode; className?: string }) {
  return <div className={cn("rounded-md border border-dashed p-6 text-sm text-muted-foreground", className)}>{children}</div>;
}

export function valueFromForm(form: HTMLFormElement, key: string) {
  return String(new FormData(form).get(key) ?? "").trim();
}

export function nullableValueFromForm(form: HTMLFormElement, key: string) {
  const value = valueFromForm(form, key);
  return value.length > 0 ? value : null;
}

export function formatDate(value: string) {
  return new Intl.DateTimeFormat("en-NL", {
    dateStyle: "medium",
    timeStyle: "short",
  }).format(new Date(value));
}
