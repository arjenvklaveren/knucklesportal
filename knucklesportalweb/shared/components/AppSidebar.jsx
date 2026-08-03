import { NavLink } from "react-router";

export function AppSidebar() {
  return (
    <aside className="sticky top-0 h-screen w-64 shrink-0 border-r border-slate-200 bg-slate-950 p-4 text-white">
      <div className="mb-8 text-lg font-semibold">Knuckles Portal</div>
      <nav aria-label="Primary navigation">
        <NavLink
          to="/dashboard"
          className={({ isActive }) =>
            `block rounded-md px-3 py-2 text-sm transition-colors ${
              isActive
                ? "bg-slate-700 text-white"
                : "text-slate-300 hover:bg-slate-800 hover:text-white"
            }`
          }
        >
          Dashboard
        </NavLink>
        <NavLink
          to="/components"
          className={({ isActive }) =>
            `block rounded-md px-3 py-2 text-sm transition-colors ${
              isActive
                ? "bg-slate-700 text-white"
                : "text-slate-300 hover:bg-slate-800 hover:text-white"
            }`
          }
        >
          Components
        </NavLink>
        <NavLink
          to="/skills"
          className={({ isActive }) =>
            `block rounded-md px-3 py-2 text-sm transition-colors ${
              isActive
                ? "bg-slate-700 text-white"
                : "text-slate-300 hover:bg-slate-800 hover:text-white"
            }`
          }
        >
          Skills
        </NavLink>
        <NavLink
          to="/experimental"
          className={({ isActive }) =>
            `block rounded-md px-3 py-2 text-sm transition-colors ${
              isActive
                ? "bg-slate-700 text-white"
                : "text-slate-300 hover:bg-slate-800 hover:text-white"
            }`
          }
        >
          Experimental
        </NavLink>
      </nav>
    </aside>
  );
}
