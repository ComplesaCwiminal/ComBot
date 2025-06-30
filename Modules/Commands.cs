

using combot.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace combot.Modules
{
    public class Commands : ModuleBase
    {
        private readonly PointsDBContext points;
        private readonly IConfiguration _config;

        public Commands(IServiceProvider services)
        {
            points = services.GetRequiredService<PointsDBContext>();
            // _config = services.GetRequiredService<IConfiguration>();
        }

        [Command("cumlmao")]
        public async Task lmao(ulong id, int ploints)
        {
            bool depronsis = false;
            if (points.EightBallAnswer != null)
            {
                List<PointThings> ds = await points.EightBallAnswer.ToListAsync();
                var lmao = ds.Where(a => a.Id == id).FirstOrDefault();
                depronsis = true;
            }
            else
            {
               
            }
            if (depronsis = false)
            {
                await points.AddAsync(new PointThings { Id = id, Points = ploints });
            }

        }


        [Command("ping")]
        public async Task Ping()
        {
            await ReplyAsync("pong");
        }
        
        [Command("ban")]
        [RequireUserPermission(GuildPermission.BanMembers, ErrorMessage ="You don't have the permission ``ban_member``!")]
        public async Task BanMember(IGuildUser user = null, [Remainder] string reason = null)
        {
            if (user == null)
            {
                await ReplyAsync("Please specify a user!"); 
                return;
            }
            if (reason == null) reason = "Not specified";

            await Context.Guild.AddBanAsync(user, 1, reason);

            var EmbedBuilder = new EmbedBuilder()
                .WithDescription($":white_check_mark: {user.Mention} was banned\n**Reason** {reason}")
                .WithFooter(footer =>
                {
                    footer
                    .WithText("User Ban Log")
                    .WithIconUrl("https://i.imgur.com/6Bi17B3.png");
                });
            Embed embed = EmbedBuilder.Build();
            await ReplyAsync(embed: embed);

            ITextChannel logChannel = Context.Client.GetChannelAsync(642698444431032330) as ITextChannel;
            var EmbedBuilderLog = new EmbedBuilder()
                .WithDescription($"{user.Mention} was banned\n**Reason** {reason}\n**Moderator** {Context.User.Mention}")
                .WithFooter(footer =>
                {
                    footer
                    .WithText("User Ban Log")
                    .WithIconUrl("https://i.imgur.com/6Bi17B3.png");
                });
            Embed embedLog = EmbedBuilderLog.Build();
            await logChannel.SendMessageAsync(embed: embedLog);

        }
    }

}
