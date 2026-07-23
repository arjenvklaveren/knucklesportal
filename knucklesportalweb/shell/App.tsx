import "./App.css";
import { AppSidebar } from "../shared/components/AppSidebar.jsx";
import { Outlet } from "react-router";

function App() {
  return (
    <div className="flex min-h-screen">
      <AppSidebar />
      <main className="min-h-screen min-w-0 flex-1">
        <Outlet />
      </main>
    </div>
  );
}

export default App;
