#!/bin/bash

# Inicia a primeira instância (porta 5001) em background
cd ~/MensageiroConsole/MensageiroConsole && dotnet run -- 5001 > /tmp/mensageiro_5001.log 2>&1 &
PID1=$!

# Aguarda um pouco para garantir que a primeira instância inicie
sleep 2

# Inicia a segunda instância (porta 5002) em background
cd ~/MensageiroConsole/MensageiroConsole && dotnet run -- 5002 > /tmp/mensageiro_5002.log 2>&1 &
PID2=$!

echo "Instâncias do mensageiro iniciadas em background."
echo "Instância 1: Porta 5001 (PID: $PID1)"
echo "Instância 2: Porta 5002 (PID: $PID2)"
echo ""
echo "Os logs estão sendo gravados em:"
echo "- /tmp/mensageiro_5001.log"
echo "- /tmp/mensageiro_5002.log"
echo ""
echo "Para encerrar os testes, execute: pkill -f 'dotnet run'"
