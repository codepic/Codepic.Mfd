"use client";
import {
  HttpTransportType,
  HubConnection,
  HubConnectionBuilder,
  LogLevel,
} from "@microsoft/signalr";

import Image from "next/image";
import { useEffect } from "react";

export default function Home() {

  let _conn: HubConnection;

  useEffect(() => {
    const connection = new HubConnectionBuilder()
    // .withUrl("https://192.168.68.55:45456/hub", {
    //   // skipNegotiation: true,
    //   // transport: HttpTransportType.WebSockets
    // })
    .withUrl("https://192.168.68.55:45457/hub")
    .withAutomaticReconnect()
    .build();

  connection.on('ServerMessage', (timeStamp, message) => {
    console.log(timeStamp, message);
  });

  connection.start().then(() => {
    _conn = connection;
  });

  }, []);

  const handleJump = () => {
    _conn.invoke('SendMessage', new Date().toDateString(), 'jump');
  }

  return (
    <div className="grid grid-rows-[20px_1fr_20px] items-center justify-items-center min-h-screen p-8 pb-20 gap-16 sm:p-20 font-[family-name:var(--font-geist-sans)]">
      <main className="flex flex-col gap-8 row-start-2 items-center sm:items-start">
        <div className="flex gap-4 items-center flex-col sm:flex-row">
          <button className="rounded-full border border-solid border-black/[.08] dark:border-white/[.145] transition-colors flex items-center justify-center hover:bg-[#f2f2f2] dark:hover:bg-[#1a1a1a] hover:border-transparent text-sm sm:text-base h-10 sm:h-12 px-4 sm:px-5 sm:min-w-44"
            onClick={handleJump}>
            JUMP!!!
          </button>
        </div>
      </main>
      <footer className="row-start-3 flex gap-6 flex-wrap items-center justify-center"></footer>
    </div>
  );
}
