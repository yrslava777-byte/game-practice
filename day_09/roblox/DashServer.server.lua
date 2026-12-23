local Players = game:GetService("Players")
local remote = game:GetService("ReplicatedStorage"):WaitForChild("RequestDash")
local lastDash = {}

Players.PlayerRemoving:Connect(function(player)
    lastDash[player.UserId] = nil
end)

local function deny(player, reason)
    print("DASH REJECT", player.UserId, reason)
    remote:FireClient(player, false, reason)
end

remote.OnServerEvent:Connect(function(player, ...)
    if select("#", ...) ~= 0 then
        deny(player, "arguments")
        return
    end
    local character = player.Character
    local humanoid = character and character:FindFirstChildOfClass("Humanoid")
    local root = character and character:FindFirstChild("HumanoidRootPart")
    if not humanoid or not root or humanoid.Health <= 0 then
        deny(player, "character")
        return
    end
    local params = RaycastParams.new()
    params.FilterType = Enum.RaycastFilterType.Exclude
    params.FilterDescendantsInstances = {character}
    local ground = workspace:Raycast(root.Position,
        Vector3.new(0, -(humanoid.HipHeight + root.Size.Y / 2 + 1), 0), params)
    if root.Anchored or not ground or humanoid.Sit then
        deny(player, "ground")
        return
    end
    local now = os.clock()
    if lastDash[player.UserId] and now - lastDash[player.UserId] < 1 then
        deny(player, "cooldown")
        return
    end
    local direction = Vector3.new(root.CFrame.LookVector.X, 0, root.CFrame.LookVector.Z)
    if direction.Magnitude < 0.1 then
        deny(player, "direction")
        return
    end
    lastDash[player.UserId] = now
    root.AssemblyLinearVelocity = direction.Unit * 65
        + Vector3.new(0, root.AssemblyLinearVelocity.Y, 0)
    remote:FireClient(player, true, "dash_started")
    print("DASH ACCEPT", player.UserId)
end)
