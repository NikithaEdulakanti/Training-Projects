import { createSlice } from "@reduxjs/toolkit";

type UserState = {
  role: "doctor" | "lab" | "admin";
};

const initialState: UserState = {
  role: "doctor",
};

const userSlice = createSlice({
  name: "user",
  initialState,
  reducers: {
    setRole(state, action) {
      state.role = action.payload;
    },
  },
});

export const { setRole } = userSlice.actions;
export default userSlice.reducer;

