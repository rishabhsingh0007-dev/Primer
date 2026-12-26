import { useEffect, useState } from "react";
import { api } from "./api.js";

export function useCohorts(setError) {
  const [cohorts, setCohorts] = useState([]);
  const [cohortId, setCohortId] = useState("");

  async function refresh() {
    try {
      const list = await api("/api/cohorts");
      setCohorts(list);
      if (!cohortId && list[0]) setCohortId(list[0].id);
    } catch (err) {
      setError(err.message);
    }
  }

  useEffect(() => { refresh(); }, []);
  return { cohorts, cohortId, setCohortId, refresh };
}

export function statusClass(status) {
  return `badge badge-${String(status || "").toLowerCase()}`;
}
