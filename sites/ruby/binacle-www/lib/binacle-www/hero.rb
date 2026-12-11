# frozen_string_literal: true

require 'binacle-sites-core'

module Binacle
  module Www
    # The top of a home page: the words and the actions on one side, the picture on the other. Part of the
    # section converter, whose helpers it uses.
    module Hero
      HERO = 'hero'
      # The parts of a hero that are not in its prose box.
      HERO_PARTS = %w[actions hero__source].freeze

      private

      def hero(blocks, looks, label, id)
        heading, *rest = blocks
        only_bands(HERO, heading, looks, label)
        pictures, copy = rest.partition { |block| block.name == 'figure' }
        raise ArgumentError, "a hero has one picture, on: #{heading.text.strip}" unless pictures.one?

        heading['class'] = 'display-1'
        add_class(pictures.first, 'hero__picture')
        opening = open_section([*(looks & Binacle::SitesCore::Sections::BANDS), HERO], id)
        hero_html(opening, hero_copy(heading, copy), pictures.first)
      end

      def hero_html(opening, copy, picture)
        <<~HTML
          #{opening}
          <div class="container hero__grid hero__grid--picture-first">
          #{copy}
          #{picture.to_html}
          </div>
          </section>
        HTML
      end

      def hero_copy(heading, blocks)
        words = blocks.take_while { |block| words?(block) && !block.classes.intersect?(HERO_PARTS) }
        parts = [heading.to_html, prose(join(words), ['prose--marketing']), *hero_parts(blocks.drop(words.size))]
        %(<div class="hero__copy">\n#{parts.join("\n")}\n</div>)
      end

      def hero_parts(blocks)
        source, actions = blocks.partition { |block| block.classes.include?('hero__source') }
        parts = source.map(&:to_html)
        parts.unshift(%(<div class="hero__actions">\n#{join(actions)}\n</div>)) if actions.any?
        parts
      end
    end
  end
end
