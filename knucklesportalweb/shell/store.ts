import { configureStore } from "@reduxjs/toolkit";
import { componentsApi } from "../components/redux/api/componentsApi.ts";

export const store = configureStore({
  reducer: {
    [componentsApi.reducerPath]: componentsApi.reducer,
  },
  middleware: (getDefaultMiddleware) =>
    getDefaultMiddleware().concat(componentsApi.middleware),
});
