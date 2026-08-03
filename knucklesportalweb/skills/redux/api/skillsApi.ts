import { createApi } from "@reduxjs/toolkit/query/react";
import { apiBaseQuery } from "../../../shared/misc/baseApi.ts";
import type { Skill } from "../../types/Skill.ts";

export const skillsApi = createApi({
  reducerPath: "skillsApi",
  baseQuery: apiBaseQuery,
  endpoints: (builder) => ({
    getSkills: builder.query<Skill[], void>({
      query: () => "skills",
    }),
  }),
});

export const { useGetSkillsQuery } = skillsApi;
