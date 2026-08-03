import { configureStore } from "@reduxjs/toolkit";
import { componentsApi } from "../components/redux/api/componentsApi.ts";
import { skillsApi } from "../skills/redux/api/skillsApi.ts";

export const store = configureStore({
  reducer: {
    [componentsApi.reducerPath]: componentsApi.reducer,
    [skillsApi.reducerPath]: skillsApi.reducer,
  },
  middleware: (getDefaultMiddleware) =>
    getDefaultMiddleware()
      .concat(componentsApi.middleware)
      .concat(skillsApi.middleware),
});
