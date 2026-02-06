import { createSlice } from "@reduxjs/toolkit";

type SettingsState = {
  theme: "light" | "dark";
  language: "en" | "hi";
};

const initialState: SettingsState = {
  theme: "light",
  language: "en",
};

const settingsSlice = createSlice({
  name: "settings",
  initialState,
  reducers: {
    toggleTheme(state) {
      state.theme = state.theme === "light" ? "dark" : "light";
    },
    setLanguage(state, action) {
      state.language = action.payload;
    },
  },
});

export const { toggleTheme, setLanguage } = settingsSlice.actions;
export default settingsSlice.reducer;

