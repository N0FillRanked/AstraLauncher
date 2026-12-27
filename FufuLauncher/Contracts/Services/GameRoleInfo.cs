/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

namespace FufuLauncher.Contracts.Services;

public record GameRoleInfo(
    string game_biz,
    string region,
    string game_uid,
    string nickname,
    int level,
    string region_name
);
