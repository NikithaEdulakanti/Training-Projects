import React from "react";
import { usePatientsQuery } from "../hooks/usePatientsQuery";

const PatientList = React.memo(() => {
  const { data, isLoading } = usePatientsQuery();

  if (isLoading) return <p>Loading patients...</p>;

  return (
    <ul>
      {data?.map((p) => (
        <li key={p.id}>
          {p.name} – Age {p.age}
        </li>
      ))}
    </ul>
  );
});

export default PatientList;
