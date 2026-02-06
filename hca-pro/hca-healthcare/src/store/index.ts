import { configureStore } from "@reduxjs/toolkit";
import userReducer from "./userSlice";
import notificationsReducer from "./notificationsSlice";
import settingsReducer from "./settingsSlice";

export const store = configureStore({
  reducer: {
    user: userReducer,
    notifications: notificationsReducer,
    settings: settingsReducer,
  },
});

export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;
