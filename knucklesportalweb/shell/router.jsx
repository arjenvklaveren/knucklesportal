import { createBrowserRouter, Navigate } from "react-router";
import App from "./App.tsx";
import { ComponentsPage } from "../components/ComponentsPage.jsx";
import { DashboardPage } from "../dashboard/DashboardPage.jsx";
import { ExperimentalPage } from "../experimental/ExperimentalPage.jsx";
import { SkillsPage } from "../skills/SkillsPage.tsx";

export const router = createBrowserRouter([
  {
    path: "/",
    element: <App />,
    children: [
      {
        index: true,
        element: <Navigate to="dashboard" replace />,
      },
      {
        path: "dashboard",
        element: <DashboardPage />,
      },
      {
        path: "components",
        element: <ComponentsPage />,
      },
      {
        path: "experimental",
        element: <ExperimentalPage />,
      },
      {
        path: "skills",
        element: <SkillsPage />,
      },
    ],
  },
]);
