import type { ReactNode } from "react";
import { NavLink } from "react-router-dom";
import {
  Archive,
  BookOpen,
  DatabaseZap,
  FileSearch,
  GitFork,
  Home,
  Landmark,
  Library,
  ShieldCheck,
} from "lucide-react";
import { cn } from "@/lib/utils";
import { apiBaseUrl } from "@/lib/api";
import { Separator } from "@/components/ui/separator";

const navItems = [
  { to: "/", label: "Dashboard", icon: Home },
  { to: "/movements", label: "Movement Map", icon: Landmark },
  { to: "/campaigns", label: "Campaign Library", icon: Archive },
  { to: "/resources", label: "Resource Commons", icon: BookOpen },
  { to: "/intelligence", label: "Intelligence Graph", icon: GitFork },
  { to: "/research", label: "Research Desk", icon: FileSearch },
  { to: "/ingestion", label: "Ingestion Jobs", icon: DatabaseZap },
  { to: "/safety", label: "Safety Principles", icon: ShieldCheck },
];

export function AppShell({ children }: { children: ReactNode }) {
  return (
    <div className="min-h-screen bg-background">
      <aside className="fixed inset-y-0 left-0 hidden w-72 border-r bg-white lg:block">
        <div className="flex h-full flex-col">
          <div className="px-6 py-5">
            <div className="flex items-center gap-3">
              <div className="flex size-10 items-center justify-center rounded-md bg-primary text-primary-foreground">
                <Library className="size-5" />
              </div>
              <div>
                <div className="text-lg font-semibold">Dwarsverband</div>
                <div className="text-xs text-muted-foreground">Movement infrastructure</div>
              </div>
            </div>
          </div>
          <Separator />
          <nav className="flex-1 space-y-1 px-3 py-4">
            {navItems.map((item) => (
              <NavLink
                key={item.to}
                to={item.to}
                end={item.to === "/"}
                className={({ isActive }) =>
                  cn(
                    "flex items-center gap-3 rounded-md px-3 py-2 text-sm font-medium text-muted-foreground transition-colors hover:bg-muted hover:text-foreground",
                    isActive && "bg-secondary text-foreground",
                  )
                }
              >
                <item.icon className="size-4" />
                {item.label}
              </NavLink>
            ))}
          </nav>
          <div className="border-t px-6 py-4 text-xs text-muted-foreground">
            <div className="font-medium text-foreground">API</div>
            <div className="mt-1 break-all">{apiBaseUrl}</div>
          </div>
        </div>
      </aside>
      <div className="lg:pl-72">
        <header className="sticky top-0 z-20 border-b bg-background/95 backdrop-blur">
          <div className="flex min-h-16 items-center justify-between px-4 sm:px-6 lg:px-8">
            <div className="lg:hidden">
              <div className="text-base font-semibold">Dwarsverband</div>
              <div className="text-xs text-muted-foreground">Movement infrastructure</div>
            </div>
            <div className="ml-auto flex items-center gap-2 text-xs text-muted-foreground">
              <ShieldCheck className="size-4 text-primary" />
              Evidence-first, AVG-aware
            </div>
          </div>
          <nav className="flex gap-1 overflow-x-auto border-t px-2 py-2 lg:hidden">
            {navItems.map((item) => (
              <NavLink
                key={item.to}
                to={item.to}
                end={item.to === "/"}
                className={({ isActive }) =>
                  cn(
                    "flex shrink-0 items-center gap-2 rounded-md px-3 py-2 text-xs font-medium text-muted-foreground",
                    isActive && "bg-secondary text-foreground",
                  )
                }
              >
                <item.icon className="size-4" />
                {item.label}
              </NavLink>
            ))}
          </nav>
        </header>
        <main className="mx-auto w-full max-w-7xl px-4 py-6 sm:px-6 lg:px-8">{children}</main>
      </div>
    </div>
  );
}
