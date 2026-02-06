import { useSelector } from "react-redux";
import { type RootState } from "../store";

const Notifications = () => {
  const notifications = useSelector(
    (state: RootState) => state.notifications.items
  );

  return (
    <div>
      {notifications.map((n) => (
        <div key={n.id}>{n.message}</div>
      ))}
    </div>
  );
};

export default Notifications;
