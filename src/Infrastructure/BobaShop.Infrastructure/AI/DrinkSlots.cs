using BobaShop.Application.DTOs.Menu;
using System.Text;
using System.Text.RegularExpressions;

namespace BobaShop.Infrastructure.AI;

internal sealed record DrinkSlots(decimal? Min, decimal? Max, int[] Categories, string[] Avoid,
    string? Flavor, string? Order, bool Similar, bool Ask)
{
    internal static string Clean(string text) => Regex.Replace(
        Regex.Replace(text.Normalize(NormalizationForm.FormD).ToLowerInvariant(),@"\p{Mn}","")
            .Replace('đ','d'), @"[^a-z0-9]+"," ").Trim();

    internal static string Normalize(string text)
    {
        // Preserve the distinction between the fruit dâu and the ordinal đầu.
        text=Regex.Replace(text.Normalize(),@"\bdâu\b","berry",RegexOptions.IgnoreCase);
        // Quantifiers must not turn into the flavor vải after accent folding.
        text=Regex.Replace(text,@"\b(?:vài|vai(?=\s+(?:mon|ly|loai|cai|do)))\b","mot so",RegexOptions.IgnoreCase);
        text=Regex.Replace(text,@"\bđầu\b","first",RegexOptions.IgnoreCase);
        text=Regex.Replace(text,@"\bđừng\b","tranh",RegexOptions.IgnoreCase);
        var q = " " + Clean(Regex.Replace(text,@"(?<=\d)[.,](?=000(?:\b|[đĐdD]))","")
            .Replace("–","-").Replace("-", " den ")) + " ";
        q=Regex.Replace(q,@"\b(mon|ly) (?:dau|first)\b|\b(?:dau|first) tien\b","thu nhat");
        q=Regex.Replace(q,@"\bban dau\b","ban first").Replace("berry","dau").Replace("banh quy","cookie");
        return Regex.Replace(q,@"\b(cf|cafe|caphe|tsua|ts|ol ong|olong|xay da|ko|kh|hong|k)\b",m=>m.Value switch
        {
            "cf" or "cafe" or "caphe" => "ca phe",
            "ts" or "tsua" => "tra sua",
            "ol ong" or "olong" => "oolong",
            "xay da" => "da xay",
            "hong" when !Regex.IsMatch(q,@"\bhong (thich|muon|ngot|uong|lay|co)\b") => "hong",
            "k" when m.Index>1 && char.IsDigit(q[m.Index-2]) => "k",
            _ => "khong"
        });
    }

    internal bool Accept(ProductDto p)
    {
        if (!p.IsAvailable || p.Price < Min || p.Price > Max ||
            Categories.Length>0 && !Categories.Contains(p.CategoryID)) return false;
        var name = " "+Clean(p.ProductName)+" ";
        var category = " "+Clean(p.CategoryName)+" ";
        var description = " "+Clean(p.Description??"")+" ";
        return (Flavor==null || name.Contains($" {Flavor} ") || description.Contains($" {Flavor} "))
            && !Avoid.Any(x=>name.Contains($" {x} ") || category.Contains($" {x} ") ||
                description.Contains($" {x} "));
    }

    private static (decimal? min,decimal? max) Budget(string q)
    {
        decimal? min=null,max=null;
        const string number=@"(\d{1,9}) *(?:k|nghin|ngan|canh|dong|d)?\b";
        static decimal Money(Group g)
        {
            var n=decimal.Parse(g.Value);
            return n<1000 ? n*1000 : n;
        }
        var range=Regex.Match(q,@"\b"+number+@" *(?:den|toi|va) *"+number);
        if (range.Success) return (Money(range.Groups[1]),Money(range.Groups[2]));
        foreach (Match m in Regex.Matches(q,@"\b"+number))
        {
            string before=q[..m.Index].TrimEnd(), after=q[(m.Index+m.Length)..].TrimStart();
            if (Regex.IsMatch(before,@"\b(mon|thu|ly|so)$") && m.Groups[1].Length==1) continue;
            var v=Money(m.Groups[1]);
            if (Regex.IsMatch(before,@"\b(khong qua|khong hon|khong tren|toi da|nhieu nhat)$")) max=v;
            else if (Regex.IsMatch(before,@"\b(tu|it nhat|toi thieu|khong duoi)$") || after.StartsWith("tro len")) min=v;
            else if (Regex.IsMatch(before,@"\b(tren|hon|cao hon)$") && !Regex.IsMatch(before,@"(it|nho|re|thap) hon$")) min=v+1;
            else if (Regex.IsMatch(before,@"\b(duoi|it hon|nho hon|re hon|thap hon)$")) max=v-1;
            else if (Regex.IsMatch(q,@"\bdung( gia)?\b")) min=max=v;
            else if (before.EndsWith("tam") || before.EndsWith("khoang")) (min,max)=(v*.9m,v*1.1m);
            else max=v;
        }
        return (min,max);
    }

    internal static DrinkSlots Parse(string q, ProductDto[] menu, DrinkSlots? previous, ProductDto[] prior)
    {
        bool Has(string pattern)=>Regex.IsMatch(q,@"\b(?:"+pattern+@")\b");
        var (min,max)=Budget(q);
        bool reset=Has("bat dau lai|lam lai|bo ngan sach|bat ky gia|khong gioi han|khong can gia");
        if (reset) previous=null;
        bool similar=Has("giong|tuong tu|thay the|thu gi khac|mon khac");
        var names=menu.Select(p=>Clean(p.CategoryName)).Distinct().OrderByDescending(n=>n.Length).ToArray();
        const string flavors="matcha|xoai|dau|dao|vai|oi|chanh|nhai|oolong|khoai|cookie|socola|chocolate|latte|tran chau|ca cao";
        var tokens=string.Join("|",names.Select(Regex.Escape))+"|tra sua|ca phe|sua chua|da xay|"+flavors+"|ngot|beo|dang|chua|tra";
        var avoid=new List<string>();
        string positive=Regex.Replace(q,@"\b(?:khong|dung|tru|bo|ne|tranh|ghet)(?: (?:co|thich|uong|muon|lay|khoai|goi y|may|ly|vi|mon|loai))* ("+tokens+@")\b(?: (?:voi|va|hay) ("+tokens+@")\b)*",m=>
        {
            avoid.Add(m.Groups[1].Value);
            avoid.AddRange(m.Groups[2].Captures.Select(c=>c.Value));
            return " ";
        });
        bool Pos(string s)=>positive.Contains(" "+s+" ");
        var group=names.FirstOrDefault(Pos);
        if (Pos("xay") && names.Contains("da xay")) group="da xay";
        if (group==null && Pos("sua chua")) group=names.FirstOrDefault(n=>n.StartsWith("sua chua"));
        bool tea=group==null && Pos("tra");
        if (tea && avoid.Contains("ngot") && names.Contains("tra nguyen ban")) group="tra nguyen ban";
        int[] categories=menu.Where(p=>group!=null ? Clean(p.CategoryName)==group :
            tea && Clean(p.CategoryName).StartsWith("tra ")).Select(p=>p.CategoryID).Distinct().ToArray();
        bool change=Has("doi|chuyen|thay vi") || categories.Length>0 &&
            previous!=null && !categories.SequenceEqual(previous.Categories);
        if (previous!=null)
        {
            if (min==null && max==null) (min,max)=(previous.Min,previous.Max);
            if (categories.Length==0 && !change) categories=previous.Categories;
            if (!change) avoid.AddRange(previous.Avoid.Where(x=>!Pos(x)));
        }
        string? flavor=flavors.Split('|').FirstOrDefault(Pos);
        if (flavor==null && !change && !similar && previous?.Flavor is {} old && !avoid.Contains(old)) flavor=old;
        if (similar) flavor=null;
        if (prior.Length>0 && !Regex.IsMatch(q,@"hon \d"))
        {
            if (Has("re hon|gia thap hon|it tien hon"))
                max=Math.Min(max??decimal.MaxValue,prior.Max(p=>p.Price)-1);
            if (Has("dat hon|mac hon|gia cao hon"))
                min=Math.Max(min??0,prior.Min(p=>p.Price)+1);
        }
        string? order=Has("re nhat|thap nhat|it tien nhat") ? "min" :
            Has("mac nhat|dat nhat|cao nhat") ? "max" :
            Has("mac|dat|dat tien|gia cao|dat xiu|dat hon") ? "high" : Has("re|binh dan|gia thap") ? "low" : null;
        bool reference=Has("mon nay|cai do|ly do|mon do|bua truoc|lan truoc|mon dau|dau tien|thu nhat|thu hai|thu ba|mon [123]");
        var named=menu.OrderByDescending(p=>p.ProductName.Length).FirstOrDefault(p=>Pos(Clean(p.ProductName)));
        bool unclear=(reference || similar) && prior.Length==0 && named==null;
        if (similar && categories.Length==0 && (named ?? prior.FirstOrDefault()) is {} source)
            categories=[source.CategoryID];
        return new(min,max,categories,avoid.Distinct().ToArray(),flavor,order,similar,unclear);
    }
}
