import { createSlice } from "@reduxjs/toolkit";

type Notification = {
  id: number;
  message: string;
};

type NotificationState = {
  items: Notification[];
};

const initialState: NotificationState = {
  items: [],
};

const notificationsSlice = createSlice({
  name: "notifications",
  initialState,
  reducers: {
    addNotification(state, action) {
      state.items.push({
        id: Date.now(),
        message: action.payload,
      });
    },
    clearNotifications(state) {
      state.items = [];
    },
  },
});

export const { addNotification, clearNotifications } =
  notificationsSlice.actions;

export default notificationsSlice.reducer;
