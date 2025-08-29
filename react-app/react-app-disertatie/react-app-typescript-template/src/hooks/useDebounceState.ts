import { useEffect, useRef, useState } from "react";

export const useDebounceState = <T>(
  initialState: T,
): [T, (newState: T) => void] => {
  const [state, setState] = useState<T>(initialState);
  const timeoutIdRef = useRef<NodeJS.Timeout | null>(null);

  const handleDebouncedState = (newState: T) => {
    if (timeoutIdRef.current) {
      clearTimeout(timeoutIdRef.current);
    }
    timeoutIdRef.current = setTimeout(() => setState(newState), 1000);
  };

  useEffect(() => {
    return () => {
      if (timeoutIdRef.current) {
        clearTimeout(timeoutIdRef.current);
      }
    };
  }, []);

  return [state, handleDebouncedState];
};
