local Players = game:GetService("Players")
local Input = game:GetService("UserInputService")
local TweenService = game:GetService("TweenService")
local remote = game:GetService("ReplicatedStorage"):WaitForChild("RequestDash")

local gui = Instance.new("ScreenGui")
gui.Name = "DashHint"
gui.ResetOnSpawn = false
gui.Parent = Players.LocalPlayer:WaitForChild("PlayerGui")
local hint = Instance.new("TextLabel")
hint.Size = UDim2.fromOffset(300, 34)
hint.Position = UDim2.new(0.5, -150, 1, -110)
hint.Text = "Q — рывок (пауза 1 секунда)"
hint.TextScaled = true
hint.TextColor3 = Color3.new(1, 1, 1)
hint.BackgroundColor3 = Color3.fromRGB(125, 68, 155)
hint.Parent = gui

Input.InputBegan:Connect(function(key, processed)
    if not processed and key.KeyCode == Enum.KeyCode.Q then
        remote:FireServer()
    end
end)

remote.OnClientEvent:Connect(function(accepted, reason)
    print("DASH CLIENT", Players.LocalPlayer.UserId, accepted, reason)
    hint.Text = accepted and "Рывок!" or ("Рывок недоступен: " .. reason)
    if accepted then
        hint.BackgroundColor3 = Color3.fromRGB(255, 151, 204)
        TweenService:Create(hint, TweenInfo.new(0.4), {
            BackgroundColor3 = Color3.fromRGB(125, 68, 155)
        }):Play()
    end
end)

if workspace:GetAttribute("RunDashChecks") then
    local character = Players.LocalPlayer.Character or Players.LocalPlayer.CharacterAdded:Wait()
    local humanoid = character:WaitForChild("Humanoid")
    local deadline = os.clock() + 40
    repeat task.wait(0.2) until humanoid.FloorMaterial ~= Enum.Material.Air or os.clock() > deadline
    task.wait(2)
    remote:FireServer()
    remote:FireServer()
    remote:FireServer({userId = 1, power = 999})
    task.wait(1.2)
    remote:FireServer()
end
