using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Collections.Generic;
using D=System.Windows.Controls.Dock;
namespace OwlStudio {
partial class Main {
    sealed class Way47 {
        public string Title,Hint,Icon,Terms;
        public Action Go;
        public Way47(string title,string hint,string icon,Action go,string more=""){
            Title=title;Hint=hint;Icon=icon;Go=go;Terms=title+" "+hint+" "+more;
        }
    }
    Border Card47(Way47 item){
        var rows=new StackPanel();
        var heading=new DockPanel();
        Dock(heading,Icon(item.Icon,p.Accent,16),D.Left,7);
        Dock(heading,Icon("next",p.Dim,12),D.Right);
        heading.Children.Add(T(item.Title,p.Ink,13,true));Stack(rows,heading);
        var sub=T(item.Hint,p.Sub,11.8);Stack(rows,sub,4);
        var card=Box(rows,p.Tint(p.Sub,.088),10,10);
        card.Margin=new Thickness(3);card.BorderThickness=new Thickness(1);card.BorderBrush=Brush(p.Tint(p.Sub,.14));
        card.Focusable=true;Tip(card,item.Title+" · "+item.Hint);
        System.Windows.Automation.AutomationProperties.SetName(card,item.Title);
        System.Windows.Automation.AutomationProperties.SetHelpText(card,item.Hint);
        card.KeyDown+=(s,e)=>{if(e.Key==Key.Enter||e.Key==Key.Space){e.Handled=true;item.Go();}};
        card.GotKeyboardFocus+=delegate{card.BorderBrush=Brush(p.Accent);};
        card.LostKeyboardFocus+=delegate{card.BorderBrush=Brush(p.Tint(p.Sub,.14));};
        Hover(card,p.Tint(p.Accent,.19));Click(card,item.Go);return card;
    }
    void Tiles47(Panel g,IEnumerable<Way47> items){
        var group=items.ToArray();if(group.Length==0)return;
        var grid=Matrix(2,(group.Length+1)/2);
        for(int j=0;j<group.Length;j++)Put(grid,Card47(group[j]),j%2,j/2);
        Stack(g,grid,4);
    }
    bool SetupHead47(DockPanel head,string title,Action again,ref int width){
        bool child=again==Wardrobe||again==WeatherLifePanel||again==LifeProfilePanel||
            again==LifeVisitsPanel||again==LifeActionPanel||again==LifeRestPanel||again==LifeQuietPanel||
            again==Suggestions||again==LifeSurprisePanel||again==Memory46Album||again==LifeActionPreferences||
            again==LifeBookmarks46||again==LifeQuestionCard46||again==LifeLabels46||again==LifeCapsule46||again==RestSettings||again==Memory46Settings||again==ResearchGallery46||title=="组会前的小助手"||again==Memory46Card;
        bool settings=again==About49||child||again==Spacing48||again==LifeCenter||again==Settings||again==Views||title=="日程文件"||
            title=="计划提醒  ·  邮件与微信推送"||again==DesktopOptions||again==Useful||again==PlanSettings||title=="组会周报 · 汇报提纲";
        if(child)width=Math.Max(width,440);
        if(again==Hub){
            Dock(head,Btn("mail","关于与反馈",About49,"两位创作者的邮箱  ·  F1",4,29,12),D.Right,5);
        }
        if(settings){
            var b=Btn("back","返回设置",Hub,"回到全部设置",4,28,12);
            b.Padding=M(7,0,7);Dock(head,b,D.Right,4);
        }
        if(child){
            var b=Btn("back","返回伙伴生活",LifeCenter,"查看伙伴的所有功能",4,28,12);
            b.Padding=M(7,0,7);Dock(head,b,D.Right,4);
        }
        var name=T(title,p.Ink,18,true);Tip(name,title);head.Children.Add(name);return settings||again==Hub;
    }
    Way47[] LifeWays47(){
        return new[]{
            new Way47("穿搭与衣柜","套装、氛围、调色与收藏","heart",()=>OpenTab(0),"服饰 换装 衣服 帽子"),
            new Way47("伙伴档案","改名、生日、性格与轮换","chat",()=>{lifeProfileIndex=opt.PetType;LifeProfilePanel();},"伙伴昵称 相遇纪念日 活跃 角色"),
            new Way47("动作与漫游","摸头、投喂、桌面探索","pin",LifeActionPanel,"交互 鼠标 停靠 双击 五连点 散步 惊喜 召回"),
            new Way47("伙伴串门","选一幕双人或三人互动","four",LifeVisitsPanel,"朋友 见面 瓜子 奶酪 合照 小剧场 "+string.Join(" ",Visit46Director.Scenes(0,1).Concat(Visit46Director.Scenes(0,2)).Concat(Visit46Director.Scenes(1,2)).Concat(Visit46Director.Scenes(0,-1)).Select(x=>x.Title))),
            new Way47("时间与天气",weather46.Online&&weather46.City!=null?SkyLine47():"联网城市、四季与作息","sun47",WeatherLifePanel,"城市 联网 自动 天气预报 位置 晴 雨 雪 作息 休眠 空闲 四季 夜班"),
            new Way47("勿扰与性能",life.Dnd?"已暂停 · 点此恢复":"演示保护、低功耗、减少动画","lock",LifeQuietPanel,"安静 暂停 屏幕共享 静音 省电 隐私"),
            new Way47("科研陪伴","专注计时、组会、日程互动","clock",Suggestions,"GPT 的建议 番茄钟 查漏 汇报"),
            new Way47("休息与情绪陪伴","休息卡、暖心文案与收藏","bell",LifeRestPanel,"喝水 语录 留言"),
            new Way47("伙伴纪念册","相遇日、成就与纪念奖励","photo",Memory46Album,"彩蛋 徽章 解锁"),
            new Way47("GPT 的惊喜建议","查旧记录、书签、研究卡和留言","list",LifeSurprisePanel,string.Join(" ",SurpriseNames46))
        };
    }
    void Overview47(){
        var g=Open("设置",Hub,false,454);
        var layout48=new Way47("设置页排版","字体、缩放、行距与图标间距","tune",Spacing48,"大小 字号 密度 紧凑 图案 间隙 文字");
        var core=new[]{
            new Way47("日历视图","连续滚动、周数与内容显示","grid",Views,"行数 标题字数 格子 全文 附件 缩略图"),
            new Way47("调整外观","主题、字号、行距与透明度","tune",Settings,"配色 颜色 大小 节日 农历 字体 不透明 分隔线"),
            new Way47("快捷键与窗口","开机自启、置顶与滚轮","lock",DesktopOptions,"开机启动 自动启动 自启动 快捷方式 误触 悬停 时间日期"),
            new Way47("导入与导出","日程位置、备份与迁移","folder",Files,"文件夹 存储 目录 路径 JSON ICS 手机 聊天 草稿"),
            new Way47("计划提醒","弹窗、邮件与微信推送","mail",PlanSettings,"SMTP 邮箱 通知 日程 提前"),
            new Way47("休息提醒",opt.Tips?"每 "+opt.TipMinutes+" 分钟 · 停留 "+opt.TipSeconds+" 秒":"已关闭 · 调整频率与样式","bell",RestSettings,"喝水 休息卡 间隔 时间 卡片"),
            new Way47("实用工具","每日总结、周报与晚间提醒","list",Useful,"复盘 记录 日记"),
            new Way47("GPT 的建议","专注计时、组会查漏","clock",Suggestions,"科研 日程互动 番茄钟")
        };
        var lifeWays=LifeWays47();
        var shortcuts=new[]{
            new Way47("查记录 · 接着安排","日程、进度和每日总结","search",Search,"回家 读书 历史 关键词 续排 查找 往年"),
            new Way47("毛色与花纹","身体、眼睛、虎纹与大小","heart",()=>OpenTab(1),"金丝熊 猫头鹰 C57 墨豆 配色"),
            new Way47("节日限定","试穿节日套装、设置自动换装","calendar",()=>{seasonPage=3;OpenTab(0);},"圣诞 春节 过年"),
            new Way47("双层氛围","叠加粒子、调色与速度","tune",()=>OpenTab(6),"星尘 银河 光环"),
            new Way47("收藏穿搭","保存套装、每天随机换装","heart",()=>OpenTab(4),"衣柜 自动换衣"),
            new Way47("桌面漫游","安分模式、出门与停靠","pin",()=>OpenTab(3),"图标 间隔"),
            new Way47("动作图鉴","试演动作、调整频率","photo",()=>{group47=0;OpenTab(2);},string.Join(" ",AllTricks())),
            new Way47("动作偏好","喜欢或屏蔽指定动作","list",LifeActionPreferences,"不喜欢"),
            new Way47("组会前的小助手","组会日期、时间和提醒","calendar",MeetingSettings46,"固定 每周"),
            new Way47("温柔情绪陪伴","添加、收藏与屏蔽文案","chat",Memory46Settings,"短句 语录")
        };
        var wrap=(DockPanel)scroller.Parent;
        var panel=new DockPanel{Margin=M(20,10,20,0)};
        var input=new TextBox{MaxLength=40};var field=Field(input);
        var overlay=new Grid();overlay.Children.Add(field);
        var placeholder=T("搜索设置，如「自启」「天气」「虎纹」",p.Dim,12);placeholder.IsHitTestVisible=false;placeholder.Margin=M(9);overlay.Children.Add(placeholder);
        var clear=Btn("close","",()=>{input.Clear();input.Focus();},"清空搜索",1,32);
        Dock(panel,clear,D.Right,6);panel.Children.Add(overlay);
        wrap.Children.Remove(scroller);Dock(wrap,panel,D.Top);wrap.Children.Add(scroller);
        var index=new[]{new Way47("关于与反馈","两位创作者的邮箱与使用说明","mail",About49,"联系 建议 需求 创作者 作者 反馈 邮箱 帮助 操作指南 投稿 bug 版本 使用说明 "+string.Join(" ",Authors49)),layout48}.Concat(core).Concat(lifeWays).Concat(shortcuts).Concat(new[]{new Way47("伙伴生活","一键预设、暂停活动与全部入口","heart",LifeCenter,"安静科研 温柔陪伴 活泼日常")}).ToArray();Way47 firstHit=null;
        Action show=()=>{
            string term=input.Text.Trim();g.Children.Clear();scroller.ScrollToTop();
            clear.Visibility=term==""?Visibility.Collapsed:Visibility.Visible;
            placeholder.Visibility=input.Text==""?Visibility.Visible:Visibility.Collapsed;
            if(term!=""){
                var scenes=new[]{Visit46Director.Scenes(1,2),Visit46Director.Scenes(1,0),Visit46Director.Scenes(2,0),Visit46Director.Scenes(0,-1)};
                var fromVisits=scenes.SelectMany((set,j)=>set.Where(sc=>sc.Title.Contains(term)).Select(sc=>new Way47(sc.Title,string.Join(" · ",sc.Pets.Select(NicknameFor))+" · 串门","four",()=>{visitChoice47=j;LifeVisitsPanel();})));
                var hits=fromVisits.Concat(index.Where(x=>x.Terms.IndexOf(term,StringComparison.OrdinalIgnoreCase)>=0).OrderByDescending(x=>x.Title.Contains(term))).ToArray();
                firstHit=hits.FirstOrDefault();
                Label(g,hits.Length==0?"没找到匹配项，试试更短的关键词":"找到 "+hits.Length+" 项  ·  回车打开首项",0);
                Tiles47(g,hits);if(pane.IsLoaded)Space48(g,opt);return;
            }
            firstHit=null;
            var hero=new DockPanel();Dock(hero,MakeBird(54),D.Left,12);Dock(hero,Icon("next",p.Accent),D.Right,5);
            var words=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
            Stack(words,T("伙伴生活   ·   "+PetName,p.Ink,15,true));Stack(words,T("单击聊天 · 双击看小惊喜 · 五连点出门",p.Sub,12),3);hero.Children.Add(words);
            var jump=Box(hero,p.Tint(p.Accent,.12),12,9);jump.Margin=new Thickness(3,0,3,1);
            Hover(jump,p.Tint(p.Accent,.22));Click(jump,LifeCenter);Stack(g,jump);
            if(loadProblems!="")Stack(g,Btn("folder","本机数据读取异常 · 查看恢复说明",Recovery49,"",3,30),5);
            Label(g,"日历与数据",10);Tiles47(g,core.Take(4));
            if(conflict!="")Info(g,conflict);
            Tiles47(g,new[]{layout48,shortcuts.First(x=>x.Title=="查记录 · 接着安排")});
            Label(g,"提醒与效率",10);Tiles47(g,core.Skip(4));
            Label(g,"伙伴快捷入口",10);Tiles47(g,new[]{lifeWays[0],lifeWays[4],lifeWays[3],lifeWays[5]});
            Stack(g,Card47(new Way47("联系创作者","欢迎提出改进建议，或告诉我们你想要的新功能","mail",About49)),9);
            Info(g,"保持程序运行才能提醒。最小化后仍会工作，点 × 会退出。",8);if(pane.IsLoaded)Space48(g,opt);
        };
        input.TextChanged+=delegate{show();};
        input.KeyDown+=(s,e)=>{if(e.Key==Key.Enter&&firstHit!=null){e.Handled=true;firstHit.Go();}};
        show();
    }
    void CompanionHome47(){
        var g=Open("伙伴生活",LifeCenter,false,454);
        var wrap=(DockPanel)scroller.Parent;
        var top=new DockPanel{Margin=M(20,8,20,0)};
        Dock(top,MakeBird(H<550?45:59),D.Left,10);
        Dock(top,Btn("",life.Dnd?"恢复活动":"暂停活动",LifePauseToggle,"日程提醒不受影响",4,30,12),D.Right,6);
        var words=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
        Stack(words,T(PetName+"   ·   "+(life.Dnd?"已暂停":life.Presentation?"演示保护中":!opt.Artwork?"已隐藏":Focusing?"专注中":"正在陪你"),p.Ink,15,true));
        Stack(words,T("三连点看表情 · 五连点出门 · 右键换装",p.Sub,12),3);
        top.Children.Add(words);wrap.Children.Remove(scroller);Dock(wrap,top,D.Top);wrap.Children.Add(scroller);
        var modes=new[]{"安静科研","温柔陪伴","活泼日常","自定义"};
        var presets=Choice(modes,life.Preset,LifeSetPreset);
        var tips=new[]{"关闭自动动作和休息卡，保留日程提醒","启用双人串门和休息卡","开启三人串门、自动探索和休息卡","保留单项设置"};
        for(int i=0;i<4;i++)Tip((FrameworkElement)presets.Children[i],tips[i]);
        Stack(g,presets);
        Info(g,new[]{"暂停自动表演和休息卡，保留计划提醒。","偶尔做动作、双人串门，打开休息卡。","增加活动，开启三人串门、探索和休息卡。","保留你为各项功能分别选择的设置。"}[life.Preset],4);
        var ways=LifeWays47();
        Label(g,"装扮与互动",10);Tiles47(g,ways.Take(4));
        Label(g,"环境与节奏",10);Tiles47(g,ways.Skip(4).Take(2));
        Label(g,"工作与生活",10);Tiles47(g,ways.Skip(6));
    }
}
}
