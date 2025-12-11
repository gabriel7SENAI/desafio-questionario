using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace desafio_questionário
{
    public class Perfil
    {
        public int pontuacaoRealista(int r1, int r2, int r3, int r4)
        {
            return r1 + r2 + r3 + r4;
        }
        public int pontuacaoInvestigativo(int i1, int i2, int i3, int i4)
        {
            return i1 + i2 + i3 + i4;
        }
        public int pontuacaoArtistico(int a1, int a2, int a3, int a4)
        {
            return a1 + a2 + a3 + a4;
        }
        public int pontuacaoSocial(int s1, int s2, int s3, int s4)
        {
            return s1 + s2 + s3 + s4;
        }
        public int pontuacaoEmpreendedor(int e1, int e2, int e3, int e4)
        {
            return e1 + e2 + e3 + e4;
        }
        public int pontuacaoConvencional(int c1, int c2, int c3, int c4)
        {
            return c1 + c2 + c3 + c4;
        }
        public void MaiorPontuacao(int pontuacaoRealista, int pontuacaoInvestigativo,
        int pontuacaoArtistico, int pontuacaoSocial, int pontuacaoEmpreendedor, int pontuacaoConvencional)
        {
            int maior = pontuacaoRealista;
            if (pontuacaoInvestigativo > maior) { maior = pontuacaoInvestigativo; }
            if (pontuacaoArtistico > maior) { maior = pontuacaoArtistico; }
            if (pontuacaoSocial > maior) { maior = pontuacaoSocial; }
            if (pontuacaoEmpreendedor > maior) { maior = pontuacaoEmpreendedor; }
            if (pontuacaoConvencional > maior) { maior = pontuacaoConvencional; }

            if (maior == pontuacaoRealista)
            {
                Console.WriteLine(" - R (Realista). Cursos que combinam com você: Mecânica, Automação, Usinagem, Eletricidade, Plastico, Costura.");
            }
            if (maior == pontuacaoInvestigativo)
            {
                Console.WriteLine(" - I (Investigativo). Cursos que combinam com você: Tecnologia da Informação, Eletroeletrônica, Manutenção, Plastico.");
            }
            if (maior == pontuacaoArtistico)
            {
                Console.WriteLine(" - A (Artístico). Cursos que combinam com você: Design de Produto, Impressão 3D, Comunicação Visual, Costura.");
            }
            if (maior == pontuacaoSocial)
            {
                Console.WriteLine(" - S (Social). Cursos que combinam com você: Segurança do Trabalho, Educação, Saúde Ocupacional.");
            }
            if (maior == pontuacaoEmpreendedor)
            {
                Console.WriteLine(" - E (Empreendedor). Cursos que combinam com você: Gestão, Vendas Técnicas, Logística.");
            }
            if (maior == pontuacaoConvencional)
            {
                Console.WriteLine(" - C (Convencional). Cursos que combinam com você: Administração, Controle de Qualidade, Planejamento.");
            }
        }
    }
}