import { createBrowserRouter, Navigate } from "react-router";
import App from "./App.tsx";
import { Dashboard } from "../dashboard/Dashboard.jsx";
import { Components } from "../components/Components.jsx";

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
        element: <Dashboard />,
      },
      {
        path: "components",
        element: <Components />,
      },
    ],
  },
]);
