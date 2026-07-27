using System;
using System.Diagnostics;
using System.IO;
using UnityEngine;

public class StockfishAIService
{
    private Process stockfish;
    private StreamWriter input;
    private StreamReader output;

    public bool StartEngine(string enginePath)
    {
        if (!File.Exists(enginePath))
        {
            UnityEngine.Debug.LogError("Stockfish not found at: " + enginePath);
            return false;
        }

        stockfish = new Process();

        stockfish.StartInfo.FileName = enginePath;
        stockfish.StartInfo.UseShellExecute = false;
        stockfish.StartInfo.RedirectStandardInput = true;
        stockfish.StartInfo.RedirectStandardOutput = true;
        stockfish.StartInfo.CreateNoWindow = true;

        try
        {
            stockfish.Start();

            input = stockfish.StandardInput;
            output = stockfish.StandardOutput;

            if (!SendCommand("uci"))
                return false;

            if (!WaitFor("uciok"))
                return false;

            if (!SendCommand("isready"))
                return false;

            if (!WaitFor("readyok"))
                return false;

            UnityEngine.Debug.Log("Stockfish started successfully.");
            return true;
        }
        catch (Exception e)
        {
            UnityEngine.Debug.LogError("Failed to start Stockfish: " + e.Message);
            return false;
        }
    }

    public ChessMoveData GetBestMove(string fen, int depth = 5)
    {
        SendCommand("position fen " + fen);
        SendCommand("go depth " + depth);

        string bestMove = "";

        while (true)
        {
            string line = output.ReadLine();

            if (line.StartsWith("bestmove"))
            {
                bestMove = line.Split(' ')[1];
                break;
            }
        }

        return ConvertStockfishMoveToChessMove(bestMove);
    }

    private bool SendCommand(string command)
    {
        if (input == null)
        {
            UnityEngine.Debug.LogError("Stockfish input is null. Engine did not start.");
            return false;
        }

        input.WriteLine(command);
        input.Flush();
        return true;
    }

    private bool WaitFor(string expected)
    {
        if (output == null)
        {
            UnityEngine.Debug.LogError("Stockfish output is null.");
            return false;
        }

        while (!stockfish.HasExited)
        {
            string line = output.ReadLine();

            if (line == null)
                return false;

            if (line.Trim() == expected)
                return true;
        }

        return false;
    }

    private ChessMoveData ConvertStockfishMoveToChessMove(string move)
    {
        // Ví dụ: e2e4
        BoardPosition from = ConvertSquareToBoardPosition(move.Substring(0, 2));
        BoardPosition to = ConvertSquareToBoardPosition(move.Substring(2, 2));

        return new ChessMoveData(from, to);
    }

    private BoardPosition ConvertSquareToBoardPosition(string square)
    {
        byte x = (byte)(square[0] - 'a');
        byte y = (byte)(square[1] - '1');

        return new BoardPosition(x, y);
    }

    public void StopEngine()
    {
        if (stockfish != null && !stockfish.HasExited)
        {
            SendCommand("quit");
            stockfish.Close();
        }
    }
}