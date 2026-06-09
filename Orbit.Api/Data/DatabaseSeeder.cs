using Microsoft.EntityFrameworkCore;
using Orbit.Api.Models;

namespace Orbit.Api.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<OrbitDbContext>();

        var seedOnStartup = configuration.GetValue("Database:SeedOnStartup", true);
        if (!seedOnStartup)
        {
            return;
        }

        try
        {
            await context.Database.EnsureCreatedAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Seeder] Aviso ao verificar tabelas: {ex.Message}. Ignorando e prosseguindo...");
        }

        // SEED DO USUÁRIO ADMIN
        try
        {
            if (!await context.Usuarios.AnyAsync())
            {
                context.Usuarios.Add(new Usuario
                {
                    Nome = "Administrador Orbit",
                    Email = "admin@orbit.com",
                    Senha = "admin123"
                });
                await context.SaveChangesAsync();
                Console.WriteLine("[Seeder] Admin injetado com sucesso.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Seeder Erro] Falha ao injetar admin: {ex.Message}");
        }

        // SEED DO ADMIN NA TABELA DE ASTRONAUTAS (para o login funcionar)
        try
        {
            var adminExiste = await context.Astronautas
                .AnyAsync(a => a.Email == "admin@orbit.com");

            if (!adminExiste)
            {
                context.Astronautas.Add(new Astronauta
                {
                    Nome = "Administrador Orbit",
                    Funcao = "Admin",
                    Email = "admin@orbit.com",
                    Senha = "admin123",
                    Fadiga = 0,
                    Hidratacao = 100,
                    Oxigenacao = 100,
                    TemperaturaCorporal = 36.5m
                });
                await context.SaveChangesAsync();
                Console.WriteLine("[Seeder] Admin injetado na tabela de astronautas com sucesso.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Seeder Erro] Falha ao injetar admin nos astronautas: {ex.Message}");
        }

        // SEED DO ASTRONAUTA MATHEUS (login do app)
        try
        {
            var matheusExiste = await context.Astronautas
                .AnyAsync(a => a.Email == "matheus@orbit.com");

            if (!matheusExiste)
            {
                context.Astronautas.Add(new Astronauta
                {
                    Nome = "Comandante Matheus",
                    Funcao = "Comandante",
                    Email = "matheus@orbit.com",
                    Senha = "123",
                    Fadiga = 20,
                    Hidratacao = 85,
                    Oxigenacao = 98,
                    TemperaturaCorporal = 36.5m
                });
                await context.SaveChangesAsync();
                Console.WriteLine("[Seeder] Astronauta Matheus injetado com sucesso.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Seeder Erro] Falha ao injetar Matheus: {ex.Message}");
        }

        if (await context.Missoes.AnyAsync())
        {
            return;
        }

        // ── ASTRONAUTAS ────────────────────────────────────────────────────────

        var bumblebee = new Astronauta
        {
            Nome = "Bumblebee",
            Funcao = "Explorador de Reconhecimento",
            Fadiga = 18,
            Hidratacao = 92,
            Oxigenacao = 99,
            TemperaturaCorporal = 36.4m
        };

        var nova = new Astronauta
        {
            Nome = "Nova Reyes",
            Funcao = "Piloto de Combate",
            Fadiga = 45,
            Hidratacao = 70,
            Oxigenacao = 96,
            TemperaturaCorporal = 37.1m
        };

        var phantom = new Astronauta
        {
            Nome = "Phantom Cross",
            Funcao = "Especialista em Stealth",
            Fadiga = 30,
            Hidratacao = 88,
            Oxigenacao = 97,
            TemperaturaCorporal = 36.8m
        };

        var ironwing = new Astronauta
        {
            Nome = "Ironwing Vega",
            Funcao = "Engenheiro de Propulsão",
            Fadiga = 72,
            Hidratacao = 48,
            Oxigenacao = 93,
            TemperaturaCorporal = 37.8m
        };

        var selene = new Astronauta
        {
            Nome = "Selene Drakar",
            Funcao = "Cientista de Astrofísica",
            Fadiga = 25,
            Hidratacao = 95,
            Oxigenacao = 99,
            TemperaturaCorporal = 36.2m
        };

        var rook = new Astronauta
        {
            Nome = "Rook Haldane",
            Funcao = "Oficial de Segurança",
            Fadiga = 55,
            Hidratacao = 62,
            Oxigenacao = 94,
            TemperaturaCorporal = 37.4m
        };

        var zephyr = new Astronauta
        {
            Nome = "Zephyr Okafor",
            Funcao = "Médica de Bordo",
            Fadiga = 38,
            Hidratacao = 80,
            Oxigenacao = 98,
            TemperaturaCorporal = 36.6m
        };

        var titan = new Astronauta
        {
            Nome = "Titan Brask",
            Funcao = "Comandante de Esquadrão",
            Fadiga = 60,
            Hidratacao = 55,
            Oxigenacao = 91,
            TemperaturaCorporal = 38.1m
        };

        // ── NAVES ──────────────────────────────────────────────────────────────

        var naveBumblebee = new Nave
        {
            Nome = "Bumblebee-X1",
            Tipo = TipoNave.Nave,
            CombustivelBateria = 94,
            TemperaturaSistema = 42.0m,
            ComunicacaoOk = true,
            StatusOperacional = StatusOperacional.Operacional
        };

        var navePhantom = new Nave
        {
            Nome = "Phantom Shadow",
            Tipo = TipoNave.Nave,
            CombustivelBateria = 77,
            TemperaturaSistema = 58.5m,
            ComunicacaoOk = true,
            StatusOperacional = StatusOperacional.Operacional
        };

        var naveIronwing = new Nave
        {
            Nome = "Ironwing Mk-IV",
            Tipo = TipoNave.Nave,
            CombustivelBateria = 41,
            TemperaturaSistema = 91.2m,
            ComunicacaoOk = false,
            StatusOperacional = StatusOperacional.Atencao
        };

        var naveSelene = new Nave
        {
            Nome = "Selene Voyager",
            Tipo = TipoNave.Nave,
            CombustivelBateria = 88,
            TemperaturaSistema = 37.8m,
            ComunicacaoOk = true,
            StatusOperacional = StatusOperacional.Operacional
        };

        var roverTitan = new Nave
        {
            Nome = "Titan Crawler",
            Tipo = TipoNave.Rover,
            CombustivelBateria = 55,
            TemperaturaSistema = 63.0m,
            ComunicacaoOk = true,
            StatusOperacional = StatusOperacional.Atencao
        };

        // ── BASES ESPACIAIS ────────────────────────────────────────────────────

        var baseArtemis = new BaseEspacial
        {
            Nome = "Artemis Prime",
            Tipo = TipoBase.BaseLunar,
            Localizacao = "Polo Sul Lunar — Cratera Shackleton",
            Energia = 91,
            Agua = 78,
            Oxigenio = 85,
            Medicamentos = 88,
            PecasManutencao = 72,
            StatusOperacional = StatusOperacional.Operacional
        };

        var baseNebula = new BaseEspacial
        {
            Nome = "Nebula Station",
            Tipo = TipoBase.EstacaoOrbital,
            Localizacao = "Órbita Baixa Terrestre — 420 km",
            Energia = 67,
            Agua = 54,
            Oxigenio = 71,
            Medicamentos = 60,
            PecasManutencao = 45,
            StatusOperacional = StatusOperacional.Atencao
        };

        var baseForge = new BaseEspacial
        {
            Nome = "Iron Forge Depot",
            Tipo = TipoBase.HubManutencao,
            Localizacao = "Lagrange L2 — Zona de Sombra",
            Energia = 88,
            Agua = 42,
            Oxigenio = 66,
            Medicamentos = 35,
            PecasManutencao = 95,
            StatusOperacional = StatusOperacional.Operacional
        };

        var baseRedDawn = new BaseEspacial
        {
            Nome = "Red Dawn Outpost",
            Tipo = TipoBase.BaseMarciana,
            Localizacao = "Marte — Vale Marineris, Setor 7",
            Energia = 29,
            Agua = 18,
            Oxigenio = 22,
            Medicamentos = 15,
            PecasManutencao = 38,
            StatusOperacional = StatusOperacional.Inoperante
        };

        // ── MISSÕES ────────────────────────────────────────────────────────────

        var missaoBumblebee = new Missao
        {
            Nome = "OP: BUMBLEBEE",
            Objetivo = "Reconhecimento de anomalias gravitacionais detectadas próximo ao cinturão de asteroides JX-7. Coletar amostras e retornar para análise.",
            Destino = "Cinturão de Asteroides JX-7",
            Status = StatusMissao.Apta,
            Nave = naveBumblebee,
            BaseSuporte = baseArtemis,
            Astronautas =
            {
                new MissaoAstronauta { Astronauta = bumblebee, PapelNaMissao = "Explorador Líder" },
                new MissaoAstronauta { Astronauta = selene,    PapelNaMissao = "Cientista de Campo" },
                new MissaoAstronauta { Astronauta = zephyr,    PapelNaMissao = "Suporte Médico" }
            }
        };

        var missaoPhantom = new Missao
        {
            Nome = "OP: DARK PHANTOM",
            Objetivo = "Infiltração e neutralização de satélite renegado em órbita estacionária. Operação silenciosa — sem transmissões ativas.",
            Destino = "Órbita Geoestacionária — Setor Delta",
            Status = StatusMissao.EmAtencao,
            Nave = navePhantom,
            BaseSuporte = baseNebula,
            Astronautas =
            {
                new MissaoAstronauta { Astronauta = phantom, PapelNaMissao = "Operador Stealth" },
                new MissaoAstronauta { Astronauta = nova,    PapelNaMissao = "Piloto de Extração" },
                new MissaoAstronauta { Astronauta = rook,    PapelNaMissao = "Segurança Tática" }
            }
        };

        var missaoIronwing = new Missao
        {
            Nome = "OP: IRONWING RESCUE",
            Objetivo = "Resgate emergencial da tripulação da estação Nebula Station após falha crítica nos sistemas de propulsão. Janela de resgate: 18 horas.",
            Destino = "Órbita Baixa Terrestre — Nebula Station",
            Status = StatusMissao.EmAtencao,
            Nave = naveIronwing,
            BaseSuporte = baseForge,
            Astronautas =
            {
                new MissaoAstronauta { Astronauta = ironwing, PapelNaMissao = "Engenheiro Chefe" },
                new MissaoAstronauta { Astronauta = titan,    PapelNaMissao = "Comandante de Resgate" }
            }
        };

        var missaoRedDawn = new Missao
        {
            Nome = "OP: RED DAWN",
            Objetivo = "Reativação do outpost marciano Red Dawn após tempestade de poeira de 40 dias. Restaurar sistemas de energia, oxigênio e comunicação.",
            Destino = "Marte — Vale Marineris",
            Status = StatusMissao.Bloqueada,
            Nave = naveSelene,
            BaseSuporte = baseRedDawn,
            Astronautas =
            {
                new MissaoAstronauta { Astronauta = selene,   PapelNaMissao = "Cientista Líder" },
                new MissaoAstronauta { Astronauta = ironwing, PapelNaMissao = "Engenheiro de Reativação" },
                new MissaoAstronauta { Astronauta = zephyr,   PapelNaMissao = "Médica de Campo" },
                new MissaoAstronauta { Astronauta = titan,    PapelNaMissao = "Segurança Perimetral" }
            }
        };

        var missaoTitan = new Missao
        {
            Nome = "OP: TITAN CRAWL",
            Objetivo = "Exploração superficial de Titã com rover terrestre. Coletar dados atmosféricos e verificar viabilidade de instalação de base permanente.",
            Destino = "Titã — Lua de Saturno",
            Status = StatusMissao.Apta,
            Nave = roverTitan,
            BaseSuporte = baseArtemis,
            Astronautas =
            {
                new MissaoAstronauta { Astronauta = titan,    PapelNaMissao = "Comandante de Superfície" },
                new MissaoAstronauta { Astronauta = bumblebee,PapelNaMissao = "Piloto do Rover" },
                new MissaoAstronauta { Astronauta = rook,     PapelNaMissao = "Oficial de Segurança" }
            }
        };

        context.AddRange(
            bumblebee, nova, phantom, ironwing, selene, rook, zephyr, titan,
            naveBumblebee, navePhantom, naveIronwing, naveSelene, roverTitan,
            baseArtemis, baseNebula, baseForge, baseRedDawn,
            missaoBumblebee, missaoPhantom, missaoIronwing, missaoRedDawn, missaoTitan
        );

        await context.SaveChangesAsync();
        Console.WriteLine("[Seeder] Universo Orbit carregado: 8 astronautas, 5 naves, 4 bases, 5 missões.");
    }
}
